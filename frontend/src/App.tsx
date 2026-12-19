import { useEffect, useState } from 'react'
import Alert from 'react-bootstrap/Alert'
import Col from 'react-bootstrap/Col'
import Container from 'react-bootstrap/Container'
import Nav from 'react-bootstrap/Nav'
import Row from 'react-bootstrap/Row'
import Tab from 'react-bootstrap/Tab'
import './App.css'
import { Loading } from './Loading';
import { NewTask } from './NewTask';
import { createTask, deleteTask, getTasks, setDone, type NewTaskInput, type Task } from "./tasks";
import { TaskList } from './TaskList';

function App() {
  const [status, setStatus] = useState("loading");
  const [lastError, setLastError] = useState("");
  const [activeKey, setActiveKey] = useState("");
  const [tasks, setTasks] = useState<Task[]>([]);
  const isLoading = status === "loading";
  const isReady = status === "ready";
  const isError = status === "error";

  const handleAddTask = async (task : NewTaskInput) => {
    setTasks([await createTask(task), ...tasks]);
    setActiveKey("upcoming"); // Switch to upcoming tab after adding a task
  };

  const fetchTasks = async() => {
    let tasks;
    try {
      tasks = await getTasks();
    } catch (ex) {
      let error = ex as Error;
      setLastError(error.message);
      setStatus("error");
      return Promise.reject(error.message);
    }
    setTasks(tasks);
    setStatus("ready");
    return tasks;
  };
  useEffect(() => {
    fetchTasks()
      .then(tasks => {
        setActiveKey(tasks?.length ? "upcoming" : "newtask");
      });
  }, []);

  const handleEditTaskDone = async (task : Task) => {
    await setDone(task);
    await fetchTasks();
  }

  const handleDeleteTask = async (task : Task) => {
    await deleteTask(task);
    await fetchTasks();
  }

  return (<>
    <Container fluid>
      <Tab.Container activeKey={activeKey} onSelect={key => key && setActiveKey(key)}>
        <Row>
          <Col md={3} xl={2} className="sidebar">
            <Nav variant="pills" className="flex-column">
              <Nav.Link eventKey="newtask" disabled={!isReady}>Add Task</Nav.Link>
              <Nav.Link eventKey="upcoming" disabled={!isReady}>Task List</Nav.Link>
            </Nav>
          </Col>
          <Col md={6} xl={8} className="content">
            { isLoading && <Loading /> }
            {
              isError &&
              <Alert variant="danger">
                {lastError || "An unknown error has occurred."}
              </Alert>
            }
            {
              isReady &&
              <Tab.Content>
                <Tab.Pane eventKey="newtask">
                  <NewTask onAddTask={handleAddTask} />
                </Tab.Pane>
                <Tab.Pane eventKey="upcoming">
                  <TaskList tasks={tasks}
                            onCreateTask={() => setActiveKey("newtask")}
                            onDeleteTask={handleDeleteTask}
                            onEditTaskDone={handleEditTaskDone} />
                </Tab.Pane>
              </Tab.Content>
            }
          </Col>
        </Row>
      </Tab.Container>
    </Container>
    </>);
}

export default App
