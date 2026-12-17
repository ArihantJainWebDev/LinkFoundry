namespace PersonalDownloader;

// Ranges are merged into one file inside the work directory. Each range is
// deleted as soon as its bytes are appended, so assembly never needs a second
// copy of the whole download.
static class PartAssembly
{
    public const string FileName = "assembled.tmp";

    public static string PathFor(Download job) => Path.Combine(job.WorkDirectory(), FileName);

    public static long PartLength(Download job, int index)
    {
        long size = job.Size.GetValueOrDefault();
        long width = size / Math.Max(1, job.Parts);
        return index == job.Parts - 1 ? size - width * index : width;
    }

    // Number of leading ranges already present in the merged file. A partially
    // appended tail is ignored; that range is still complete in its own file.
    public static int MergedParts(Download job)
    {
        if (job.Parts <= 1 || job.Size is not long || !File.Exists(PathFor(job))) return 0;
        long length = new FileInfo(PathFor(job)).Length;
        long end = 0;
        for (int i = 0; i < job.Parts; i++)
        {
            end += PartLength(job, i);
            if (length < end) return i;
        }
        return job.Parts;
    }

    public static long SavedBytes(Download job)
    {
        if (job.Parts <= 1 || job.Size is not long)
            return Enumerable.Range(0, job.Parts)
                .Sum(i => File.Exists(job.Part(i)) ? new FileInfo(job.Part(i)).Length : 0L);
        int merged = MergedParts(job);
        long total = 0;
        for (int i = 0; i < job.Parts; i++)
        {
            long length = PartLength(job, i);
            if (i < merged) total += length;
            else if (File.Exists(job.Part(i)))
                total += Math.Min(new FileInfo(job.Part(i)).Length, length);
        }
        return total;
    }
}
