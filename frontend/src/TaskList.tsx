import { useState } from 'react';
import { Button, Form, ListGroup, Stack } from 'react-bootstrap';
import type { Task } from "./tasks";
import { TaskPriorityBadge } from './TaskPriorityBadge';
import { formatDueDate } from './utils';

export interface TaskListProps {
    tasks: Task[] | null;
    onCreateTask: () => void;
    onEditTaskDone: (task: Task) => void;
    onDeleteTask: (task: Task) => void;
}

export function TaskList({ tasks, onCreateTask, onEditTaskDone, onDeleteTask }: TaskListProps) {
    const [confirmDeleteTask, setConfirmDeleteTask] = useState<Task | null>(null);

    const clearConfirmDeleteTask = () => setConfirmDeleteTask(null);


    if (!tasks?.length) {
        return (
            <p>
                No tasks yet. <Button variant="link" className="p-0 align-baseline" onClick={onCreateTask}>Create one</Button> to get started.
            </p>
        );
    }

    const onDoneChanged = (task: Task, event: React.ChangeEvent<HTMLInputElement>) => {
        task = {... task, done: event.target.checked };
        onEditTaskDone(task);
    };

    return (
        <ListGroup variant="flush">
            {tasks.map(task => (
                <ListGroup.Item key={task.id} className="task-item">
                    <Stack direction="horizontal" gap={3}>
                        <Form.Check type="checkbox"
                                    checked={task.done}
                                    onChange={e => onDoneChanged(task, e)} />
                        <Stack direction="vertical" gap={2}>
                            <div>
                                {
                                    task.done
                                        ? <del>{task.title}</del>
                                        : <span>{task.title}</span>
                                }
                                
                                <TaskPriorityBadge priority={task.priority} />
                            </div>
                            {
                                task.dueDate &&
                                <small>Due: {formatDueDate(task.dueDate)}</small>
                            }
                        </Stack>
                        {confirmDeleteTask?.id === task.id ? (
                            <Stack direction="horizontal" gap={2}>
                                <Button variant="outline-primary" size="sm" onClick={() => onDeleteTask(task)}>Confirm</Button>
                                <Button variant="outline-secondary" size="sm" onClick={clearConfirmDeleteTask}>Cancel</Button>
                            </Stack>
                        ) : (
                            <Button variant="outline-danger" size="sm" onClick={() => setConfirmDeleteTask(task)}>
                                Delete
                            </Button>
                        )}
                    </Stack>
                </ListGroup.Item>
            ))}
        </ListGroup>
    )
}