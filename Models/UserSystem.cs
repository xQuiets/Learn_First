using System;
using System.Collections.Generic;

namespace LearnEmployees.Models;

/// <summary>
/// Пользователи системы
/// </summary>
public partial class UserSystem
{
    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    public int IdUserSystem { get; set; }

    /// <summary>
    /// Логин для входа в систему
    /// </summary>
    public string Login { get; set; } = null!;

    /// <summary>
    /// Хеш пароля (SHA256)
    /// </summary>
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string FirstName { get; set; } = null!;

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    public string LastName { get; set; } = null!;

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual ICollection<UserProgress> UserProgresses { get; set; } = new List<UserProgress>();
}
