function drawCard(index, status, description){
    return `<div id="task-${index}" class="card">
        <div class="task-menu">
            <div class="menu-bar  ${status}">...</div>
            <ul class="task-menu-items">
                <li><a id="edit-task-${index}" onClick="editTask(${index}); return false;">Edit</a></li>
                <li><a id="delete-task-${index}" onClick="deleteTask(${index}); return false;">Delete</a></li>
            </ul>
        </div>
        ${description}
    </div>`
}

async function drawTodoCards(){
    const response = await fetch('/tasks');
    const tasks = await response.json();
    let output = '';

    tasks.forEach((task) => {
        if(task.status == 0){
            output += drawCard(task.id, "todo", task.description);
        }
    });

    return output;
}

async function drawDoingCards(){
    const response = await fetch('/tasks');
    const tasks = await response.json();
    let output = '';

    tasks.forEach((task) => {
        if(task.status == 1){
            output += drawCard(task.id, "doing", task.description);
        }
    });

    return output;
}



async function drawDoneCards(){
    const response = await fetch('/tasks');
    const tasks = await response.json();
    let output = '';

    tasks.forEach((task) => {
        if(task.status == 2){
            output += drawCard(task.id, "done", task.description);
        }
    });

    return output;
}

function drawAllCards(){
    drawTodoCards().then(result => {
        document.getElementById('todo-cards').innerHTML = result;
    });
    drawDoingCards().then(result => {
        document.getElementById('doing-cards').innerHTML = result;
    });
    drawDoneCards().then(result => {
        document.getElementById('done-cards').innerHTML = result;
    });
}

async function createOrUpdateTask(){
    let id = document.getElementById('task-id').value;
    let description = document.getElementById('task-description').value;
    let status = document.getElementById('task-status').value;

    if(status && description){

        const taskDto = {
            status,
            description
        };
        
        if(id){
            await fetch('/tasks/' + id, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(taskDto)
            })
            document.getElementById('task-message').innerHTML = 'Update task ' + id;
        }else{
            const response = await fetch('/tasks', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(taskDto)
            })
            const task = await response.json();
            document.getElementById('task-message').innerHTML = 'Created task ' + task.id;
        }
        
        document.getElementById('task-id').value = '';
        document.getElementById('task-description').value = '';
        document.getElementById('task-status').value = '0';
        document.getElementById('add-task').innerHTML = 'Add';
    }else{
        document.getElementById('task-message').innerHTML = 'Please enter a task description and select a status';
    }
    
    drawAllCards();
}

async function deleteTask(id){
    await fetch('/tasks/' + id, {
        method: 'DELETE',
        headers: {
            'Content-Type': 'application/json'
        }
    })
    document.getElementById('task-message').innerHTML = 'Deleted task ' + id;

    drawAllCards();
}

async function editTask(id){
    const response = await fetch('/tasks/' + id);
    const task = await response.json();
    
    document.getElementById('task-id').value = id;
    document.getElementById('task-description').value = task.description;
    document.getElementById('task-status').value = task.status;
    document.getElementById('add-task').innerHTML = 'Update';
}

drawAllCards();