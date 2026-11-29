import { BrowserRouter, Route, Routes } from "react-router-dom";
import { Layout } from "./components/Layout";

function HomePage() {
  return (
    <section>
      <div className="card">
        <h1 style={{ marginTop: 0, color: "var(--mtss-navy)" }}>
          MTSS — Socle Technique Opérationnel (Étape 1)
        </h1>
        <p style={{ color: "var(--mtss-muted)" }}>
          Plateforme de simulation et d&apos;entraînement à la planification opérationnelle et à la
          coordination (ASP.NET Core .NET 8 LTS, SignalR, PostgreSQL/PostGIS, React/TypeScript).
        </p>
        <ul>
          <li><strong>MOD-00 :</strong> Cadrage, Git, ADR-001..006, licences et registre des risques — Terminé</li>
          <li><strong>MOD-01 :</strong> Solution .NET 8, API ASP.NET Core, SPA React/TS, Docker Compose, Nginx TLS &amp; CI — Terminé</li>
          <li><strong>MOD-02 :</strong> Schéma PostgreSQL/PostGIS (33 tables), migrations EF Core 8 et seeder fictif — Terminé</li>
        </ul>
      </div>
    </section>
  );
}

function PlaceholderPage({ title }: { title: string }) {
  return (
    <div className="card">
      <h2 style={{ marginTop: 0, color: "var(--mtss-navy)" }}>{title}</h2>
      <p style={{ color: "var(--mtss-muted)" }}>
        Module planifié dans les étapes suivantes de la roadmap MTSS.
      </p>
    </div>
  );
}

export function App() {
  return (
    <BrowserRouter>
      <Layout>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/scenarios" element={<PlaceholderPage title="Scénarios (MOD-06)" />} />
          <Route path="/exercises" element={<PlaceholderPage title="Exercices & COP 2D/3D (MOD-07..10)" />} />
          <Route path="/admin" element={<PlaceholderPage title="Administration & Audit (MOD-21)" />} />
        </Routes>
      </Layout>
    </BrowserRouter>
  );
}

export default App;
