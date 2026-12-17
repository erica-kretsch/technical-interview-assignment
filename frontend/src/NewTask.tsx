import { useState } from 'react'
import { Alert, Button, Form } from 'react-bootstrap';
import { ValidationError, type NewTaskInput, type TaskPriority } from "./tasks";

export interface NewTaskProps {
    onAddTask: (task: NewTaskInput) => Promise<void>;
}

interface ErrorState {
    title?: string | null;
    other?: string | null;
}

export function NewTask({ onAddTask }: NewTaskProps) {
    const [title, setTitle] = useState('');
    const [priority, setPriority] = useState<TaskPriority>("medium");
    const [dueDate, setDueDate] = useState('');
    const [errors, setErrors] = useState<ErrorState>({});

    const MAX_TITLE_LENGTH = 120;

    const validate = () => {
        let errors: ErrorState = {};
        if (!title)
            errors.title = "A title is required.";
        else if (title.length > MAX_TITLE_LENGTH)
            errors.title = `Title must be ${MAX_TITLE_LENGTH} characters or less.`;

        setErrors(errors);
        return Object.keys(errors).length === 0;
    };

    const handleTitleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setTitle(e.target.value);
        setErrors(prev => { const {title, ...result} = prev; return result; });
    };

    const dismissOtherErrors = () => {
        setErrors(prev => { const {other, ...result} = prev; return result; });
    }

    const handleSubmit = async (e: React.SubmitEvent) => {
        e.preventDefault();
        if (!validate())
            return;

        try {
            await onAddTask({title, priority, dueDate: dueDate || null});
        } catch (error) {
            if (error instanceof ValidationError) {
                setErrors(prev => ({...prev, [error.field]: error.message}));
                return;
            } else if (error instanceof Error) {
                setErrors(prev => ({...prev, other: error.message}));
                return;
            }
            throw error;
        }
        setTitle('');
        setPriority("medium");
        setDueDate('');
        setErrors({});
    }

    return (<>
        {
            errors.other &&
            <Alert variant="danger" onClose={dismissOtherErrors} dismissible>
                {errors.other}
            </Alert>
        }
        <Form onSubmit={handleSubmit} noValidate>
            <Form.Group className="mb-3" controlId="newTask.Title">
                <Form.Label>Title</Form.Label>
                <Form.Control required value={title}
                              onChange={handleTitleChange}
                              placeholder="Add a short and informative title." />
                <small className={title.length > MAX_TITLE_LENGTH ? "text-danger" : ""}>
                    {MAX_TITLE_LENGTH - title.length} characters left.
                </small>
                {errors.title && <Alert variant="danger">{errors.title}</Alert>}
            </Form.Group>
            <Form.Group className="mb-3" controlId="newTask.Priority">
                <Form.Label>Priority</Form.Label>
                <Form.Control as="select" value={priority}
                              onChange={e=>setPriority(e.target.value as TaskPriority)}>
                    <option value="low">Low</option>
                    <option value="medium">Medium</option>
                    <option value="high">High</option>
                </Form.Control>
            </Form.Group>
            <Form.Group className="mb-3" controlId="newTask.DueDate">
                <Form.Label>Due Date</Form.Label>
                <Form.Control type="date" value={dueDate}
                              onChange={e=>setDueDate(e.target.value)} />
            </Form.Group>
            <Button variant="primary" type="submit">
                Create Task
            </Button>
        </Form>
    </>);
}