using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// Список вопросов, выданных на экзамене, и ответы пользователя
/// </summary>
public partial class ExamQuestion
{
    /// <summary>
    /// Идентификатор записи
    /// </summary>
    public int IdExamQuestion { get; set; }

    /// <summary>
    /// Ссылка на экзамен
    /// </summary>
    public int IdExam { get; set; }

    /// <summary>
    /// Ссылка на вопрос
    /// </summary>
    public int IdQuestion { get; set; }

    /// <summary>
    /// Выбранный пользователем ответ (A, B, C или D)
    /// </summary>
    public string SelectedOption { get; set; } = null!;

    /// <summary>
    /// Верно ли ответил пользователь (1 - да, 0 - нет)
    /// </summary>
    public bool IsCorrect { get; set; }

    public virtual Exam IdExamNavigation { get; set; } = null!;

    public virtual Question IdQuestionNavigation { get; set; } = null!;
}
