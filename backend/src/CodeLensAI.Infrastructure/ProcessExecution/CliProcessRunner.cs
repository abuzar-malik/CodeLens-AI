using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using CodeLensAI.Application.Interfaces;
using CodeLensAI.Application.Models;

namespace CodeLensAI.Infrastructure.ProcessExecution;

/// <summary>
/// Executes static analysis CLI tools safely without invoking a shell or executing user code.
/// </summary>
public sealed class CliProcessRunner : IProcessRunner
{
    public async Task<ProcessRunResult> RunAsync(ProcessRunRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.ExecutablePath))
        {
            return new ProcessRunResult(false, false, -1, string.Empty, string.Empty, "Executable path is empty.");
        }

        using var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = request.ExecutablePath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        if (!string.IsNullOrWhiteSpace(request.WorkingDirectory) && Directory.Exists(request.WorkingDirectory))
        {
            process.StartInfo.WorkingDirectory = request.WorkingDirectory;
        }

        foreach (var arg in request.Arguments)
        {
            process.StartInfo.ArgumentList.Add(arg);
        }

        try
        {
            if (!process.Start())
            {
                return new ProcessRunResult(false, false, -1, string.Empty, string.Empty, "Process failed to start.");
            }
        }
        catch (Win32Exception ex)
        {
            return new ProcessRunResult(false, false, -1, string.Empty, string.Empty, ex.Message);
        }
        catch (Exception ex)
        {
            return new ProcessRunResult(false, false, -1, string.Empty, string.Empty, ex.Message);
        }

        var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(request.TimeoutSeconds, 1, 180)));

        try
        {
            await process.WaitForExitAsync(timeoutCts.Token);
            var stdout = await stdoutTask;
            var stderr = await stderrTask;
            return new ProcessRunResult(true, false, process.ExitCode, stdout, stderr);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            TryKillProcess(process);
            return new ProcessRunResult(true, true, -1, string.Empty, string.Empty, "Process timed out.");
        }
    }

    private static void TryKillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}
