namespace VisionLearn.Server.Services;

public static class ClassificationMath
{
    public static double[] Softmax(float[] logits)
    {
        float max = logits.Max();
        double[] result = new double[logits.Length];
        double sum = 0;

        for (int i = 0; i < logits.Length; i++)
        {
            result[i] = Math.Exp(logits[i] - max);
            sum += result[i];
        }

        for (int i = 0; i < result.Length; i++)
        {
            result[i] /= sum;
        }

        return result;
    }

    public static List<(int Index, double Value)> TopK(double[] values, int k)
    {
        var best = new List<(int Index, double Value)>(k + 1);

        for (int i = 0; i < values.Length; i++)
        {
            if (best.Count == k && values[i] <= best[^1].Value)
            {
                continue;
            }

            int position = best.Count;
            while (position > 0 && best[position - 1].Value < values[i])
            {
                position--;
            }

            best.Insert(position, (i, values[i]));

            if (best.Count > k)
            {
                best.RemoveAt(best.Count - 1);
            }
        }

        return best;
    }
}
