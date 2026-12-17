import Badge from 'react-bootstrap/Badge';
import type { TaskPriority } from "./tasks";


export function TaskPriorityBadge({ priority } : { priority: TaskPriority }) {
    let colorVariant: string;
    let displayText: string;
    switch (priority) {
        case "low":
            colorVariant = "info";
            displayText = "Low";
            break;
        case "medium":
            colorVariant = "warning";
            displayText = "Medium";
            break;
        case "high":
            colorVariant = "danger";
            displayText = "High";
            break;
    }
    return (<Badge className="ms-2" bg={colorVariant} pill>{displayText}</Badge>);
}