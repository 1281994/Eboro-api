namespace Eboro_api.Features.CreditEvaluation.Services
{
    // ── Respuesta raíz ────────────────────────────────────────────────────────
    public class QualitativeEvaluationFullResponse
    {
        public int    QualitativeEvaluationId { get; set; }
        public int    ProspectId              { get; set; }
        public DateOnly EvaluationDate        { get; set; }
        public short?  TotalWeight            { get; set; }
        public double? TotalRating            { get; set; }
        public string? Assessment             { get; set; }
        public DateTime? CreatedAt            { get; set; }
        public DateTime? UpdatedAt            { get; set; }
        public bool?   IsActive               { get; set; }

        /// <summary>
        /// Lista de análisis reagrupados por fuente consultada.
        /// Cada entrada representa una fuente y contiene los macro criterios (análisis)
        /// aportados por dicha fuente.
        /// </summary>
        public List<QualitativeAnalysisBySourceFullResponse> SourcesAnalyses { get; set; } = new();
    }

    public class QuantitativeEvaluationFullResponse 
    {
        public int    QuantitativeEvaluationId { get; set; }
        public int    ProspectId              { get; set; }
        public DateOnly EvaluationDate        { get; set; }
        public decimal TotalPositive          { get; set; }
        public decimal TotalNegative          { get; set; }
        public decimal NetCashFlow            { get; set; }
        public decimal PaymentCapacity        { get; set; }
        public string? AnalystAssessment      { get; set; }
        public DateTime? CreatedAt            { get; set; }
        public DateTime? UpdatedAt            { get; set; }
        public bool IsActive                  { get; set; }

        public List<QuantitativeEvaluationDetailFullResponse> Details { get; set; } = new();
    }

    public class QuantitativeEvaluationDetailFullResponse 
    {
        public int QuantitativeEvaluationDetailId { get; set; }
        public int MacroCriterionId { get; set; }
        public string MacroCriterionName { get; set; } = string.Empty;
        public decimal ReceivedValue { get; set; }
    }

    /// <summary>
    /// Respuesta que agrupa tanto las evaluaciones cualitativas como cuantitativas de un prospecto.
    /// </summary>
    public class CreditEvaluationFullResponse
    {
        public DateOnly EvaluationDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public QualitativeEvaluationFullResponse? Qualitative { get; set; }
        public QuantitativeEvaluationFullResponse? Quantitative { get; set; }
    }

    public class CreditEvaluationsByCustomerResponse 
    {
        public CreditEvaluationFullResponse? LatestEvaluation { get; set; }
        public List<CreditEvaluationFullResponse> PreviousEvaluations { get; set; } = new();
    }

    // ── Un análisis (variable/macro criterio) ────────────────────────────────
    public class QualitativeAnalysisFullResponse
    {
        public int    QualitativeAnalysisId { get; set; }
        public int    MacroCriterionId      { get; set; }
        public string MacroCriterionName    { get; set; } = string.Empty;
        public string MacroCriterionVariableType { get; set; } = string.Empty;
        public long   QuestionnaireId       { get; set; }
        public short? QuestionnaireType     { get; set; }
        public string AnalysisCode          { get; set; } = string.Empty;
        public DateOnly AnalysisDate        { get; set; }
        public double PercentageWeight      { get; set; }
        public double AverageScore          { get; set; }

        /// <summary>Rating (calificación ponderada) para este análisis en esta evaluación.</summary>
        public double Rating                { get; set; }

        /// <summary>
        /// Respuestas agrupadas por fuente consultada para este análisis.
        /// </summary>
        public List<QualitativeAnalysisAnswersBySourceFullResponse> Details { get; set; } = new();
    }

    public class QualitativeAnalysisAnswersBySourceFullResponse
    {
        public int? ConsultedSourceId { get; set; }
        public string Fuente { get; set; } = string.Empty;

        /// <summary>
        /// Preguntas y respuestas correspondientes a esta fuente.
        /// </summary>
        public List<QualitativeAnalysisDetailFullResponse> Details { get; set; } = new();
    }

    // ── Nueva estructura: agrupación por fuente (invertida respecto a la anterior) ──
    public class QualitativeAnalysisBySourceFullResponse
    {
        public int ConsultedSourceId { get; set; }
        public string SourceName { get; set; } = string.Empty;

        /// <summary>
        /// Macro criterios (análisis) informados por esta fuente.
        /// </summary>
        public List<MacroCriterionBySourceResponse> MacroCriterions { get; set; } = new();
    }

    public class MacroCriterionBySourceResponse
    {
        public int MacroCriterionId { get; set; }
        public string MacroCriterionName { get; set; } = string.Empty;
        public long QuestionnaireId { get; set; }
        public string AnalysisCode { get; set; } = string.Empty;

        /// <summary>
        /// Detalle con la pregunta del macro criterio y la opción seleccionada (equivalence scale id).
        /// </summary>
        public List<MacroCriterionDetailBySourceResponse> Details { get; set; } = new();
    }

    public class MacroCriterionDetailBySourceResponse
    {
        public long MacroCriterionQuestionId { get; set; }
        public string MacroCriterionQuestion { get; set; } = string.Empty;
        public int EquivalenceScaleId { get; set; }
        public string EquivalenceScaleLegend { get; set; } = string.Empty;
    }

    // ── Detalle de una pregunta respondida ───────────────────────────────────
    public class QualitativeAnalysisDetailFullResponse
    {
        public int  QualitativeAnalysisDetailId  { get; set; }
        public long MacroCriterionQuestionId     { get; set; }
        public string MacroCriterionQuestion     { get; set; } = string.Empty;
        public int  EquivalenceScaleId           { get; set; }
        public string EquivalenceScaleLegend     { get; set; } = string.Empty;
        public short  EquivalenceScaleNumericValue { get; set; }
    }
    // ── Catálogo jerárquico para el formulario de creación ────────────────────

    public class EvaluationOptionMacroCriterionResponse
    {
        public int MacroCriterionId { get; set; }
        public string Variable { get; set; } = string.Empty;
        public decimal? PesoGlobal { get; set; }
        public List<EvaluationOptionLevelResponse> Niveles { get; set; } = new();
    }

    public class EvaluationOptionConsultedSourceResponse
    {
        public int ConsultedSourceId { get; set; }
        public string Fuente { get; set; } = string.Empty;
        public List<EvaluationOptionMacroCriterionResponse> MacroCriteria { get; set; } = new();
    }

    public class EvaluationOptionLevelResponse
    {
        public int Nivel { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public List<EvaluationOptionQuestionResponse> Preguntas { get; set; } = new();
    }

    public class EvaluationOptionQuestionResponse
    {
        public long MacroQuestionCriterionId { get; set; }
        public string Pregunta { get; set; } = string.Empty;
        public int ConsultedSourceId { get; set; }
        public string Fuente { get; set; } = string.Empty;
        public List<EvaluationOptionAnswerResponse> Respuestas { get; set; } = new();
    }

    public class EvaluationOptionAnswerResponse
    {
        public int EquivalenceScaleId { get; set; }
        public string Opcion { get; set; } = string.Empty;
        public short Puntos { get; set; }
    }

    public class QuestionnaireResponse
    {
        public long QuestionnaireId { get; set; }
        public long QuestionnaireCode { get; set; }
        public short QuestionnaireType { get; set; }
        public string QuestionnaireTypeName { get; set; } = string.Empty;
        public bool Status { get; set; }
    }

    // ── Macro criterios (variables) ───────────────────────────────────────────
    public class MacroCriterionResponse
    {
        public int       MacroCriterionId   { get; set; }
        public string    Name               { get; set; } = string.Empty;
        public string    VariableType       { get; set; } = string.Empty;
        public string?   Observation        { get; set; }
        public decimal?  PercentageWeight   { get; set; }
        public short?    EvaluationFunction { get; set; }
        public bool      Status             { get; set; }
        public DateTime? CreatedAt          { get; set; }
        public DateTime? UpdatedAt          { get; set; }
    }
}
