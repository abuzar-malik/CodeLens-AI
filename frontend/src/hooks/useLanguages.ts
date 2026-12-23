import { useEffect, useState } from 'react';
import { fetchLanguages } from '../api/languagesApi';
import type { LanguageDto } from '../types/review';

const FALLBACK_LANGUAGES: LanguageDto[] = [
  {
    key: 'java',
    displayName: 'Java',
    fileExtension: '.java',
    isEnabled: true,
    phase: 1,
    description:
      'Phase 1 active module: non-executing static analysis with AI-enriched explanations and fix suggestions.',
    sampleCode: `import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.Statement;

public class UserRepository {
    private static final String DB_PASSWORD = "hardcoded-secret-123";

    public String findUserEmail(Connection conn, String username) {
        String email = null;
        try {
            Statement stmt = conn.createStatement();
            String query = "SELECT email FROM users WHERE username = '" + username + "'";
            ResultSet rs = stmt.executeQuery(query);
            if (rs.next()) {
                email = rs.getString("email");
            }
            if (username == "admin") {
                System.out.println("Admin login checked");
            }
        } catch (Exception e) {
        }
        return email;
    }
}`,
  },
];

export function useLanguages() {
  const [languages, setLanguages] = useState<LanguageDto[]>(FALLBACK_LANGUAGES);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    fetchLanguages()
      .then((data) => {
        if (active && data.length > 0) {
          setLanguages(data);
          setError(null);
        }
      })
      .catch((err: unknown) => {
        if (active) {
          setError(err instanceof Error ? err.message : 'Unable to load languages from API');
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  return { languages, loading, error };
}
