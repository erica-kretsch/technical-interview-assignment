import ListGroup from "react-bootstrap/ListGroup";
import { TaskItemPlaceholder } from "./TaskItemPlaceholder";

export function Loading() {
    return (
        <ListGroup>
            {[...Array(3)].map((_, i) => <TaskItemPlaceholder key={i} />)}
        </ListGroup>
    )
}