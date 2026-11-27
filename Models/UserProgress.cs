using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// Прогресс изучения вопросов пользователями
/// </summary>
public partial class UserProgress
{
    /// <summary>
    /// Идентификатор записи прогресса
    /// </summary>
    public int IdUserProgress { get; set; }

    /// <summary>
    /// Ссылка на пользователя
    /// </summary>
    public int IdUserSystem { get; set; }

    /// <summary>
    /// Ссылка на вопрос
    /// </summary>
    public int IdQuestion { get; set; }

    /// <summary>
    /// Статус изучения (new, red, yellow, green)
    /// </summary>
    public string QuestionStatus { get; set; } = null!;

    /// <summary>
    /// Дата и время последнего ответа
    /// </summary>
    public DateTime LastUpdated { get; set; }

    public virtual Question IdQuestionNavigation { get; set; } = null!;

    public virtual UserSystem IdUserSystemNavigation { get; set; } = null!;
}
