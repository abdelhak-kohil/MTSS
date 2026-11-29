namespace MTSS.Domain.Enums;

public enum RoleScope { System = 0, Exercise = 1 }
public enum ExerciseStatus { Brouillon = 0, Pret = 1, EnCours = 2, Suspendu = 3, Termine = 4, Archive = 5 }
public enum EntityOperationalStatus { Disponible = 0, EnDeplacement = 1, EnMission = 2, EnSoutien = 3, Degrade = 4, Indisponible = 5, Maintenance = 6 }
public enum MselTriggerType { Manual = 0, Scheduled = 1, Conditional = 2 }
public enum MselEventStatus { Planifie = 0, Declenche = 1, AccuseReception = 2, EnTraitement = 3, Cloture = 4, Annule = 5 }
public enum ChannelType { General = 0, Organization = 1, Bilateral = 2, Excon = 3 }
public enum MessagePriority { Normal = 0, Important = 1, Urgent = 2 }
public enum ReportType { Sitrep = 0, ResourceRequest = 1, IncidentReport = 2 }
public enum ReportStatus { Brouillon = 0, Soumis = 1, Accuse = 2 }
public enum DecisionStatus { Brouillon = 0, Soumise = 1, EnRevue = 2, Approuvee = 3, Rejetee = 4, RevisionDemandee = 5 }
public enum CoordinationTaskCategory { Operationnelle = 0, Tactique = 1, Logistique = 2, Administrative = 3, Incident = 4 }
public enum CoordinationTaskStatus { AFaire = 0, EnCours = 1, Bloque = 2, Termine = 3, Annule = 4 }
public enum AuditOutcome { Success = 0, Denied = 1, Error = 2 }
