using System.ComponentModel.DataAnnotations;

namespace Eboro_api.Features.CreditEvaluation.Models
{
    /// <summary>
    /// Payload raíz para crear una evaluación de crédito completa (Cualitativa y/o Cuantitativa).
    /// </summary>
    public class CreateCreditEvaluationDto
    {
        /// <summary>ID del prospecto al que se aplica la evaluación.</summary>
        [Required]
        public int CustomerId { get; set; }

        /// <summary>Fecha de la evaluación.</summary>
        [Required]
        public DateOnly EvaluationDate { get; set; }

        /// <summary>Datos de la evaluación cualitativa (opcional).</summary>
        public QualitativeEvaluationInputDto? Qualitative { get; set; }

        /// <summary>Datos de la evaluación cuantitativa (opcional).</summary>
        public QuantitativeEvaluationInputDto? Quantitative { get; set; }
    }

    /// <summary>
    /// Datos correspondientes a quantitative_evaluations
    /// </summary>
    public class QuantitativeEvaluationInputDto
    {
        [Required] public decimal TotalPositive { get; set; }
        [Required] public decimal TotalNegative { get; set; }
        [Required] public decimal NetCashFlow { get; set; }
        [Required] public decimal PaymentCapacity { get; set; }
        public string? AnalystAssessment { get; set; }

        /// <summary>
        /// Lista de resultados de cada variable cuantitativa.
        /// Se insertarán en 'quantitative_evaluation_details'.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un detalle cuantitativo.")]
        public List<QuantitativeEvaluationDetailInputDto> Details { get; set; } = new();
    }

    public class QuantitativeEvaluationDetailInputDto
    {
        [Required] public int MacroCriterionId { get; set; }
        [Required] public decimal ReceivedValue { get; set; }
    }

    /// <summary>
    /// Datos correspondientes a qualitative_evaluations
    /// </summary>
    public class QualitativeEvaluationInputDto
    {
        [Required] public short TotalWeight { get; set; }
        [Required] public double TotalRating { get; set; }
        public string? Assessment { get; set; }

        /// <summary>
        /// Lista de análisis cualitativos.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un análisis cualitativo.")]
        public List<QualitativeAnalysisInputDto> Analyses { get; set; } = new();
    }

    public class QualitativeAnalysisInputDto
    {
        [Required] public int MacroCriterionId { get; set; }
        [Required] public long QuestionnaireId { get; set; }
        
        [Required]
        [MaxLength(16)]
        public string AnalysisCode { get; set; } = string.Empty;
        
        [Required] public DateOnly AnalysisDate { get; set; }
        [Required] public double PercentageWeight { get; set; }
        [Required] public double AverageScore { get; set; }
        [Required] public double Rating { get; set; }

        /// <summary>
        /// Respuestas agrupadas por fuente consultada (p.e. solicitante, referente1, referente2).
        /// Cada elemento contiene el ConsultedSourceId y las respuestas realizadas para esa fuente.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos una fuente con sus detalles.")]
        public List<QualitativeAnalysisAnswersBySourceInputDto> Details { get; set; } = new();
    }

    public class QualitativeAnalysisDetailInputDto
    {
        [Required] public long MacroCriterionQuestionId { get; set; }
        [Required] public int EquivalenceScaleId { get; set; }
    }

    public class QualitativeAnalysisAnswersBySourceInputDto
    {
        /// <summary>
        /// Identificador de la fuente consultada (ConsultedSourceId) a la que pertenecen estas preguntas.
        /// </summary>
        [Required]
        public int ConsultedSourceId { get; set; }

        /// <summary>
        /// Respuestas a las preguntas correspondientes a esta fuente.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "Cada fuente debe incluir al menos una respuesta.")]
        public List<QualitativeAnalysisDetailInputDto> Details { get; set; } = new();
    }
}
