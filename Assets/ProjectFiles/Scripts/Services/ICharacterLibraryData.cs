using System.Collections.Generic;
using ProjectFiles.Scripts.Base;

namespace ProjectFiles.Scripts.Services
{
    public interface ICharacterLibraryData
    {
        List<CharacterBase> Characters { get; }
    }
}