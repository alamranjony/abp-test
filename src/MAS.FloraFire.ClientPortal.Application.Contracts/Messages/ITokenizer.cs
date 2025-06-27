using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Messages;

public interface ITokenizer
{
    string Replace(string template, IEnumerable<Token> tokens, bool htmlEncode);
}
