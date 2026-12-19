const APP_BASE = import.meta.env.VITE_API_BASE_URL || "http://localhost:8000";

export type TaskPriority = "low" | "medium" | "high";

export interface Task {
    id: number;
    title: string;
    priority: TaskPriority;
    dueDate: string | null;
    done: boolean;
}

export type NewTaskInput = Pick<Task, "title" | "priority" | "dueDate">;

export class ValidationError extends Error {
    public readonly field;
    constructor(field: string, message: string) {
        super(message);
        this.field = field;
    }
}

async function apiFetch(uri: string, init?: RequestInit) {
    const res = await fetch(uri, init);
    if (res.ok) return res;
    else if (res.status === 422) {
        const errors = await res.json();
        throw new ValidationError(errors.field, errors.message);
    } else {
        throw new Error(`Status ${res.status} does not indicate success.`);
    }
}

export async function createTask(task: NewTaskInput): Promise<Task> {
    let res = await apiFetch(`${APP_BASE}/tasks`, {
        method: "POST",
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify(task)
    });

    return await res.json();
}

export async function getTasks(): Promise<Task[]> {
    let res = await apiFetch(`${APP_BASE}/tasks`);
    return res.json();
}

export async function updateTask(task: Task): Promise<void> {
    await apiFetch(`${APP_BASE}/tasks/${task.id}`, {
        method: "PUT",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(task)
    });
}

export async function setDone(task: Task): Promise<void> {
    await apiFetch(`${APP_BASE}/tasks/${task.id}`, {
        method: "PATCH",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ done: task.done })
    });
}

export async function deleteTask(task: Task): Promise<void> {
    await apiFetch(`${APP_BASE}/tasks/${task.id}`, {
        method: "DELETE"
    });
}
