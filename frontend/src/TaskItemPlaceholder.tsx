import { ListGroup, Placeholder, Stack } from "react-bootstrap";

export function TaskItemPlaceholder() {
    return (
        <ListGroup.Item className="task-item">
            <Stack direction="horizontal" gap={3}>
                <Stack direction="vertical" gap={2} className="w-100">
                    <Placeholder animation="glow" className="d-flex align-items-center gap-2">
                        <Placeholder xs={5} />
                        <Placeholder className="rounded-pill">
                            <span className="invisible">Medium</span>
                        </Placeholder>
                    </Placeholder>
                    <Placeholder animation="glow">
                        <Placeholder xs={3} size="sm" />
                    </Placeholder>
                    </Stack>
                    <Placeholder.Button variant="danger">
                        <span className="invisible">Delete</span>
                    </Placeholder.Button>
                </Stack>
        </ListGroup.Item>
    );
}