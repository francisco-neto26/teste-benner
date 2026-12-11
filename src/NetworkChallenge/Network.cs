namespace NetworkChallenge;

public class Network
{
    private readonly int _totalElements;
    private readonly HashSet<int>[] _connections;

    public Network(int totalElements)
    {
        if (totalElements <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalElements), "O número de elementos deve ser maior que zero.");

        _totalElements = totalElements;
        _connections = new HashSet<int>[totalElements + 1];

        for (int i = 1; i <= totalElements; i++)
        {
            _connections[i] = new HashSet<int>();
        }
    }

    public void connect(int firstElement, int secondElement)
    {
        ValidateElements(firstElement, secondElement);

        if (_connections[firstElement].Contains(secondElement))
            throw new InvalidOperationException("Os elementos já estão conectados.");

        _connections[firstElement].Add(secondElement);
        _connections[secondElement].Add(firstElement);
    }

    public void disconnect(int firstElement, int secondElement)
    {
        ValidateElements(firstElement, secondElement);

        if (!_connections[firstElement].Contains(secondElement))
            throw new InvalidOperationException("Os elementos não estão conectados diretamente.");

        _connections[firstElement].Remove(secondElement);
        _connections[secondElement].Remove(firstElement);
    }

    public bool query(int firstElement, int secondElement)
    {
        return levelConnection(firstElement, secondElement) > 0;
    }

    public int levelConnection(int firstElement, int secondElement)
    {
        ValidateElements(firstElement, secondElement);

        if (_connections[firstElement].Contains(secondElement))
            return 1;

        var visited = new bool[_totalElements + 1];
        var queue = new Queue<(int Element, int Level)>();

        visited[firstElement] = true;
        queue.Enqueue((firstElement, 0));

        while (queue.Count > 0)
        {
            var (current, level) = queue.Dequeue();

            foreach (var neighbor in _connections[current])
            {
                if (neighbor == secondElement)
                    return level + 1;

                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue((neighbor, level + 1));
                }
            }
        }

        return 0;
    }

    private void ValidateElements(int firstElement, int secondElement)
    {
        ValidateElement(firstElement, nameof(firstElement));
        ValidateElement(secondElement, nameof(secondElement));

        if (firstElement == secondElement)
            throw new ArgumentException("Os elementos devem ser diferentes.");
    }

    private void ValidateElement(int element, string paramName)
    {
        if (element < 1 || element > _totalElements)
            throw new ArgumentOutOfRangeException(paramName, $"O elemento deve estar entre 1 e {_totalElements}.");
    }
}
