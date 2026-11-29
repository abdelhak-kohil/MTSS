import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import App from "../App";

describe("MTSS App Shell", () => {
  it("affiche le bandeau de classification et la page d'accueil socle", () => {
    render(<App />);
    expect(screen.getByRole("status", { name: /classification/i })).toHaveTextContent("EXERCICE");
    expect(screen.getByText(/Socle Technique Opérationnel/i)).toBeInTheDocument();
  });
});
