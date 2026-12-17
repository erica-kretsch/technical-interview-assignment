import { Button, Modal } from "react-bootstrap";
import type { Task } from "./tasks";
import { formatDueDate } from "./utils";

export interface DeleteModalProps {
    task: Task | null;
    onConfirm: (task: Task) => void;
    onCancel: () => void;
}

export function DeleteModal({ task, onConfirm, onCancel } : DeleteModalProps) {
    return (
        <Modal show={Boolean(task)} onHide={onCancel}>
            <Modal.Header closeButton>
                <Modal.Title>Delete Task?</Modal.Title>
            </Modal.Header>
            <Modal.Body>
                Are you sure you want to delete <strong>{task?.title}</strong>
                {task?.dueDate ? `Due ${formatDueDate(task.dueDate)}` : null}?
            </Modal.Body>
            <Modal.Footer>
                <Button variant="secondary" onClick={onCancel}>Cancel</Button>
                <Button variant="danger" onClick={() => task && onConfirm(task)}>Delete</Button>
            </Modal.Footer>
        </Modal>
    );
}