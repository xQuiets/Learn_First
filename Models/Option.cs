using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

public partial class Option
{
    /// <summary>
    /// id вопроса
    /// </summary>
    public int IdOption { get; set; }

    /// <summary>
    /// хранит вариант ответа (абсд)
    /// </summary>
    public string OptionLetter { get; set; } = null!;

    /// <summary>
    /// вариант ответа
    /// </summary>
    public string TextOption { get; set; } = null!;

    /// <summary>
    /// ссылка на вопрос
    /// </summary>
    public int QuestionId { get; set; }

    public virtual Question Question { get; set; } = null!;
}
