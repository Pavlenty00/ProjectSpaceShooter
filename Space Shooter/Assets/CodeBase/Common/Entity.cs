using UnityEngine;

/// <summary>
/// Базовый класс всех интерактивных объектов на стцене.
/// </summary>
namespace Common
{
    public abstract class Entity : MonoBehaviour
    {
        /// <summary>
        /// Название объекта для пользователя.
        /// </summary>
        [SerializeField] private string m_Nicname;
        public string Nicname => m_Nicname;
    }

}
