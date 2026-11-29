import { ReactNode } from "react";
import { NavLink } from "react-router-dom";
import { ClassificationBanner } from "./ClassificationBanner";

interface LayoutProps {
  bannerLabel?: string;
  bannerColorHex?: string;
  children: ReactNode;
}

export function Layout({ bannerLabel, bannerColorHex, children }: LayoutProps) {
  return (
    <div className="app-shell">
      <ClassificationBanner label={bannerLabel} colorHex={bannerColorHex} />
      <header className="app-topbar">
        <div className="app-brand">
          <span>MTSS</span>
          <span style={{ fontWeight: 400, color: "var(--mtss-muted)", fontSize: "0.88rem" }}>
            Système de simulation et d&apos;entraînement (v1.0)
          </span>
        </div>
        <span className="status-pill">Socle Étape 1 — Prêt</span>
      </header>
      <div className="app-body">
        <aside className="app-sidebar" aria-label="Navigation principale">
          <nav>
            <ul>
              <li><NavLink to="/" end>Tableau de bord</NavLink></li>
              <li><NavLink to="/scenarios">Scénarios</NavLink></li>
              <li><NavLink to="/exercises">Exercices</NavLink></li>
              <li><NavLink to="/admin">Administration</NavLink></li>
            </ul>
          </nav>
        </aside>
        <main className="app-main">{children}</main>
      </div>
    </div>
  );
}
