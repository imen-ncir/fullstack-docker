import { useEffect, useState } from "react";
import "./App.css";

const URL_BASE = "http://localhost:8080/api";

type user = {
  id: number;
  name: string;
  email: string;
};
const App = () => {
  const [users, setUsers] = useState<user[]>([]);

  useEffect(() => {
    fetch(URL_BASE + "/user")
      .then((res) => res.json())
      .then((data) => setUsers(data))
      .catch((err) => {
        console.log("err: ", err);
      });
  }, []);

  return (
    <div className="content">
      <h1>List of users</h1>
      {users.map((u) => {
        return (
          <li key={u?.id}>
            {u?.name} - {u?.email}
          </li>
        );
      })}
    </div>
  );
};

export default App;
