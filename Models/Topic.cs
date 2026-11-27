using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// Темы для обучения
/// </summary>
public partial class Topic
{
    /// <summary>
    /// Идентификатор темы
    /// </summary>
    public int IdTopic { get; set; }

    /// <summary>
    /// Название темы
    /// </summary>
    public string NameTopic { get; set; } = null!;

    /// <summary>
    /// Описание темы
    /// </summary>
    public string? DescriptionTopic { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
