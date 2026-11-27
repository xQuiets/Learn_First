using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// База вопросов
/// </summary>
public partial class Question
{
    /// <summary>
    /// Идентификатор вопроса
    /// </summary>
    public int IdQuestion { get; set; }

    /// <summary>
    /// Ссылка на тему
    /// </summary>
    public int IdTopic { get; set; }

    /// <summary>
    /// Текст вопроса
    /// </summary>
    public string TextQuestion { get; set; } = null!;

    /// <summary>
    /// Правильный ответ (A, B, C или D)
    /// </summary>
    public string CorrectOption { get; set; } = null!;

    /// <summary>
    /// Обоснование правильного ответа
    /// </summary>
    public string Explanation { get; set; } = null!;

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    public virtual Topic IdTopicNavigation { get; set; } = null!;

    public virtual ICollection<Option> Options { get; set; } = new List<Option>();

    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}
