export function formatDueDate(date: string | null): string | null {
    if (!date)
        return null;
    return new Date(`${date}T00:00:00`).toLocaleDateString();
}