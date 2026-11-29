interface ClassificationBannerProps {
  label?: string;
  colorHex?: string;
}

export function ClassificationBanner({
  label = "EXERCICE — DONNEES FICTIVES",
  colorHex = "#1B365D",
}: ClassificationBannerProps) {
  return (
    <div
      role="status"
      aria-label="Niveau de classification de l'instance"
      className="classification-banner"
      style={{ backgroundColor: colorHex }}
    >
      {label}
    </div>
  );
}
