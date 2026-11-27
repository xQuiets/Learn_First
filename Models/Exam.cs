using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// Записи о сдаче экзаменов
/// </summary>
public partial class Exam
{
    /// <summary>
    /// Идентификатор экзамена
    /// </summary>
    public int IdExam { get; set; }

    /// <summary>
    /// Ссылка на пользователя
    /// </summary>
    public int IdUserSystem { get; set; }

    /// <summary>
    /// Дата и время начала сдачи экзамена
    /// </summary>
    public DateTime ExamDate { get; set; }

    public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    public virtual UserSystem IdUserSystemNavigation { get; set; } = null!;
}
