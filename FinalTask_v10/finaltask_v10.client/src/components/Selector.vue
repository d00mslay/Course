<template>
    <div class="container-1">
        <p> Выбранные элементы</p>
        <div class=" container-2" v-if="curProject.code != ''">
            <ul>
                <li> {{updatedProject.code}}</li>
                <li> <textarea v-model="updatedProject.title"></textarea> </li>
                <li>
                    <input type="checkbox" id="updatedProjectCheckBox" v-model="updatedProject.isActive" />
                    <label for="updatedProjectCheckBox"> {{this.updatedProject.isActive ? "Активен" : "Не активен"}} </label>
                </li>
                <li> <button @click="updateProject(updatedProject)"> Применить изменения </button> </li>
                <li> <button @click="deleteProject(curProject)"> Удалить </button> </li>
            </ul>

        </div>
        <div v-if="updatedTask.id != ''" class="container-2">
            <ul>
                <li> {{updatedTask.id}}</li>
                <li> <textarea v-model="updatedTask.title"></textarea></li>
                <li>
                    <input type="checkbox" id="updatedTaskCheckBox" v-model="updatedTask.isActive" :disabled="!curProject.isActive" />
                    <label for="updatedTaskCheckBox"> {{this.updatedTask.isActive ? "Активна" : "Не активна"}}</label>
                </li>
                <li> <button @click="updateTask(updatedTask)"> Применить изменения </button> </li>
                <li> <button @click="deleteTask(curTask)"> Удалить </button> </li>
            </ul>

        </div>

        <div v-if="updatedPlan.id != ''" class="container-2">
            <ul>
                <li> {{updatedPlan.id}}</li>
                <li>
                    <label> Задача </label>
                    <input type="number" v-model="updatedPlan.taskId" :disabled="!isTaskActive" />
                </li>
                <li> {{updatedPlan.completionDate}}</li>
                <li>
                    <label> Затраченное время </label>
                    <input type="number" v-model="updatedPlan.timeAmount" />
                </li>
                <li>
                    <label> Описание </label>
                    <textarea v-model="updatedPlan.description"></textarea>
                </li>
                <li> <button @click="updatePlan(updatedPlan)"> Применить изменения </button> </li>
                <li> <button @click="deletePlan(curPlan)"> Удалить </button> </li>
            </ul>
        </div>
    </div>




    <div v-if="projects" class="container-1">
        <p> Проекты </p>
        <div v-if="!isProjectFormVisible" class="container-2"
             @click="showForm(showProjectForm)"> + </div>
        <div v-else class="container-2">
            <ul>
                <li>
                    <textarea v-model="newProject.title"
                              rows="1"
                              cols="1"
                              type="text"
                              placeholder="Название проекта"> </textarea>
                </li>
                <li>
                    <input v-model="newProject.isActive"
                           type="checkbox"
                           id="newProjectCheckBox" />
                    <label for="newProjectCheckBox"> {{this.newProject.isActive ? "Активен" : "Не активен"}} </label>
                </li>
                <li>
                    <button @click="addProject(newProject)"> Создать </button>
                </li>
                <li>
                    <button @click="hideForm(hideProjectForm)">Отмена</button>
                </li>
            </ul>
        </div>
        <div v-for="project in projects"
             :key="project.code"
             @click="selectProject(project)"
             class="container-2"
             :class="{ active: this.curProject.code === project.code}">
            <ul>
                <li>{{project.code}} </li>
                <li>{{project.title}} </li>
                <li>{{project.isActive ? "Активный" : "Не активный"}} </li>
            </ul>
        </div>
        <!-- TO DO: добавить хуесес -->

    </div>
    <div class="container-1">
        <p> Задачи </p>
        <div v-if="curProject.code != ''" class="container-2">
            <div v-if="!isTaskFormVisible" class="container-2"
                 @click="showForm(showTaskForm)"> + </div>
            <div v-else class="container-2">
                <ul>
                    <li>
                        <textarea v-model="newTask.title"
                                  type="text"
                                  placeholder="Название задачи"> </textarea>
                    </li>
                    <li>
                        <input v-model="newTask.isActive"
                               type="checkbox"
                               id="newTaskCheckBox" />
                        <label for="newTaskCheckBox"> {{this.newTask.isActive ? "Активна" : "Не активна"}} </label>
                    </li>
                    <li>
                        <button @click="addTask(newTask)"> Создать </button>
                    </li>
                    <li>
                        <button @click="hideForm(hideTaskForm)">Отмена</button>
                    </li>
                </ul>
            </div>
        </div>
        <div v-for="task in tasks"
             :key="task.title"
             class="container-2"
             @click="selectTask(task)"
             :class="{active: curTask.id == task.id, inactive: !task.isActive}">
            <ul>
                <li> {{task.id}}</li>
                <li>{{task.title}} </li>
                <li>{{task.isActive ? "Активна" : "Не активна"}} </li>
            </ul>
        </div>

    </div>
    <div class="container-1">
        <div>
            <p> Проводки </p>
            <ul>
                <li class="container-plan-1">
                    <input type="radio" value="all" v-model="interval" />
                    <label>За всё время</label>
                </li>
                <li class="container-plan-1">
                    <input type="radio" value="month" v-model="interval" />
                    <label>За месяц</label>
                    <input v-if="interval=='month' " type="month" v-model="selectedMonth" />
                </li>
                <li class="container-plan-1">
                    <input type="radio" value="day" v-model="interval" />
                    <label>За день</label>
                    <input v-if="interval=='day'" type="date" v-model="selectedDay" />
                </li>
            </ul>


            <br />
            <button @click="getPlans()"> Показать </button>
        </div>
        <div v-if="curTask.isActive" class="container-2">
            <div v-if="!isPlanFormVisible" class="container-2" @click="showForm(showPlanForm)">+</div>
            <div v-else class="container-2">
                <ul>
                    <li> {{`Задача: ${this.curTask.id}`}} </li>
                    <li>
                        <label> Сотрудник </label>
                        <input v-model="authorId" :disabled="isFixedAuthor" placeholder="ID сотрудника" />
                    </li>
                    <li>
                        <label> Затраченное время </label>
                        <input v-model="newPlan.timeAmount"
                               type="number"
                               min="1"
                               max="24"
                               placeholder="Затраченное время" />
                    </li>
                    <li>
                        <label> Описание </label>
                        <textarea v-model="newPlan.description"
                                  type="text"
                                  placeholder="Описание"> </textarea>
                    </li>
                    <li><button @click="addPlan(newPlan)"> Создать </button></li>
                    <li><button @click="hideForm(hidePlanForm)">Отмена</button></li>
                </ul>

            </div>
        </div>
        <div v-for="plan in plans"
             :key="plan.id"
             class="container-2"
             @click="selectPlan(plan)"
             :class="{active: curPlan.id == plan.id}">
            <ul>
                <li> {{plan.id}}</li>
                <li> {{`Задача ${plan.taskId}`}}</li>
                <li> {{plan.completionDate}}</li>
                <li> {{`Часов: ${plan.timeAmount}`}} </li>
                <li> {{plan.description}}</li>
            </ul>
        </div>
    </div>
    <div class="progress-container">
        <div class="container-2">
            <p> Прогресс </p>
            <ul>
                <li>
                    <label>Идентификатор сотрудника</label>
                    <input v-if="!isFixedAuthor" type="number" v-model="authorId" />
                    <div v-else> {{this.authorId}} </div>
                </li>
                <li>
                    <button @click="getEmployeeHours()"> Отследить результат</button>
                </li>
                <li>
                    <div class="progress-indicator" :class="{
                         'progress-below' : hourCount < 8,
                         'progress-exact': hourCount == 8,
                         'progress-above': hourCount > 8}">
                         {{`${hourCount}/8`}}
                    </div>
                </li>
            </ul>

        </div>
    </div>
</template>


<script>
    export default {
        data() {
            return {
                curProject: { code: "", title: "", isActive: false },
                newProject: { code: "", title: "", isActive: false },
                updatedProject: { code: "", title: "", isActive: false },
                isProjectFormVisible: false,

                projects: [],

                curTask: { id: "", title: "", isActive: false },
                newTask: { id: "", title: "", isActive: false },
                updatedTask: { id: "", title: "", isActive: false },
                isTaskFormVisible: false,

                tasks: [],

                curPlan: { id: "", taskId: "", completionDate: "", timeAmount: 1, description: "" },
                newPlan: { id: "", taskId: "", timeAmount: 1, description: "" },
                updatedPlan: { id: "", taskId: "", completionDate: "", timeAmount: 1, description: "" },
                isPlanFormVisible: false,
                plan: [],
                isTaskActive: true,
                authorId: "",
                isFixedAuthor: false,

                hourCount: 0,

                interval: "all",
                selectedMonth: null,
                selectedDay: null,

                plans: [],

                loading: false,
                error: null
            }
        },
        methods: {
            print(interval) {
                if (interval == "all") console.log(new URLSearchParams({
                    mode: interval,
                    time: (new Date().getFullYear()).toString()
                }).toString());

                if (interval == "month" && this.selectedMonth) console.log(new URLSearchParams({
                    mode: interval,
                    time: this.selectedMonth
                }).toString());
                if (interval == "day" && this.selectedDay) console.log(new URLSearchParams({
                    mode: interval,
                    time: this.selectedDay
                }).toString());
            },
            selectProject(project) {
                this.curProject = project;
                this.curTask = { id: "", title: "", isActive: false };
                this.updatedTask = this.curTask;
                this.tasks = [];
                this.getTasks(this.curProject);
                this.updatedProject.code = project.code;
                this.updatedProject.title = project.title;
                this.updatedProject.isActive = project.isActive;
            },
            hideProjectForm() {
                this.isProjectFormVisible = false;
                this.newProject = { code: "", title: "", isActive: false };
            },
            hideTaskForm() {
                this.isTaskFormVisible = false;
                this.newTask = { id: "", title: "", isActive: false };
            },
            hidePlanForm() {
                this.isPlanFormVisible = false;
                this.newPlan = { id: "", taskid: "", timeamount: 1 };
            },
            hideForm(func) {
                func();
            },
            showProjectForm() { this.isProjectFormVisible = true; },
            showTaskForm() { this.isTaskFormVisible = true; },
            showPlanForm() { this.isPlanFormVisible = true; },
            showForm(func) { func(); },

            async addProject(project) {
                console.log("Добавление проекта");
                project.title = project.title.replace(/\n/g, ' ').replace(/\s{2,}/g, ' ');
                //project.isActive = (project.isActive === "Да" ? true : false);
                this.error = null;
                try {
                    const params = new URLSearchParams({
                        title: project.title,
                        isActive: project.isActive
                    });
                  
                    const response = await fetch(`Project?${params.toString()}`, {
                        method: "POST"
                    });

                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        const { newcode } = await response.json();
                        console.log("Успешно добавлен");
                        alert("Успешно добавлен");
                        this.getProjects();
                    }

                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
                finally {
                    this.hideForm(this.hideProjectForm);
                }
            },

            async updateProject(updatedProject) {
                console.log("Изменение проекта");
                updatedProject.title = updatedProject.title.replace(/\n/g, ' ').replace(/\s{2,}/g, ' ');
                //updatedProject.isActive = (updatedProject.isActive === "Активный" ? true : false);
                const params = new URLSearchParams({
                    code: updatedProject.code,
                    newTitle: updatedProject.title,
                    newStatus: updatedProject.isActive
                });
                try {
                    const response = await fetch(`Project?${params.toString()}`, {
                        method: "PUT"
                    });

                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        updatedProject.isActive = (updatedProject.isActive === true ? "Активный" : "Не активный");
                        this.curProject = updatedProject;
                        alert("Проект изменён");
                        this.getProjects();
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                    this.error = err.message;
                }
            },
            async deleteProject(delProject) {

                const params = new URLSearchParams({
                    code: delProject.code
                });
                console.error('Удаление проекта');
                try {
                    const response = await fetch(`Project?${params.toString()}`, {
                        method: "DELETE"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        this.curProject = { code: "", title: "", isActive: false };
                        this.updatedProject = { code: "", title: "", isActive: false };
                        this.getProjects();
                        console.log('Проект удалён');
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                    this.error = err.message;
                }

            },
            async updateTask(updatedTask) {
                updatedTask.title = updatedTask.title.replace(/\n/g, ' ').replace(/\s{2,}/g, ' ');
                const param = new URLSearchParams({
                    id: updatedTask.id,
                    newTitle: updatedTask.title,
                    isActive: updatedTask.isActive
                });
                console.log(`Изменяем задачу ${updatedTask.id}`);
                try {
                    const response = await fetch(`Task?${param.toString()}`, {
                        method: "PUT"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        this.curTask = updatedTask;
                        this.getTasks(this.curProject);
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            },
            async getTasks(project) {
                const params = new URLSearchParams({
                    projectCode: project.code
                });
                console.log(`Загружает задания проекта: ${project.code}`);
                try {
                    const response = await fetch(`Task?${params.toString()}`, {
                        method: "GET"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        const data = await response.json();
                        this.tasks = data;
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            },
            selectTask(task) {
                this.curTask = task;
                this.updatedTask.id = task.id;
                this.updatedTask.title = task.title;
                this.updatedTask.isActive = task.isActive;
                this.curPlan = { id: "", taskId: "", completionDate: "", timeAmount: 1, description: "" };
                this.updatedPlan = { id: "", taskId: "", completionDate: "", timeAmount: 1, description: "" };
            },
            async deleteTask(task) {
                const param = new URLSearchParams({
                    id: task.id
                });
                console.log(`Удаление задачи: ${task.id}`);
                try {
                    const response = await fetch(`Task?${param.toString()}`, {
                        method: "DELETE"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        alert("Задача удалена");
                        this.getTasks(this.curProject);
                        this.curTask = { id: "", title: "", isActive: false };
                        this.getPlans();
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            },
            async addTask(newTask) {
                console.log(`Создаём задачу для проекта ${this.curProject.code}`);
                newTask.title = newTask.title.replace(/\n/g, ' ').replace(/\s{2,}/g, ' ');
                const params = new URLSearchParams({
                    projectCode: this.curProject.code,
                    title: newTask.title,
                    isActive: newTask.isActive
                });
                try {
                    const response = await fetch(`Task?${params.toString()}`, {
                        method: "POST"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        const { newid } = await response.json();
                        console.log("Успешно добавлен");
                        alert("Успешно добавлен");
                        this.getTasks(this.curProject);
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                } finally {

                    this.hideForm(this.hideTaskForm);
                }
            },
            async getTaskById(id) {
                try {
                    const response = await fetch(`Task/GetTaskById?taskId=${id}`);
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        const data = await response.json();
                        return data.isActive;
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                    return false;
                }
            },
            async getProjects() {
                console.log("Загрузка проектов");
                this.loading = true;
                this.error = null;
                try {
                    const response = await fetch("Project");

                    //const text = await response.text();
                    //console.log("Текст ответа:", text);
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }

                    const data = await response.json();

                    this.projects = data;
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                } finally {
                    this.loading = false;
                }
            },
            async selectPlan(plan) {
                this.curPlan = plan;
                this.updatedPlan = JSON.parse(JSON.stringify(plan));
                this.isTaskActive = await this.getTaskById(plan.taskId);
            },

            async getPlans() {
                let params = new URLSearchParams();

                if (this.interval == "all") {
                    params.append('mode', this.interval);
                    params.append('date', new Date().getFullYear().toString());
                }
                else if (this.interval == "month" && this.selectedMonth) {
                    params.append('mode', this.interval);
                    params.append('date', this.selectedMonth);
                }
                else if (this.interval == "day" && this.selectedDay) {
                    params.append('mode', this.interval);
                    params.append('date', this.selectedDay);
                }
                try {
                    const response = await fetch(`Plan?${params.toString()}`);
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        const data = await response.json();
                        this.plans = data;
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);

                }
            },
            async addPlan(newPlan) {
                if (!Number.isInteger(Number(newPlan.timeAmount))) return;
                if (this.hourCount + newPlan.timeAmount > 24)
                { alert("Общее время за сегодня превышает 24 часа"); return; }
                const params = new URLSearchParams({
                    taskId: this.curTask.id,
                    employeeId: this.authorId,
                    completionDate: (new Date()).toISOString().split('T')[0],
                    timeAmount: newPlan.timeAmount,
                    description: newPlan.description
                });
                try {
                    const response = await fetch(`Plan?${params.toString()}`, {
                        method: "POST"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        alert("Успешно добавлен");
                        this.isFixedAuthor = true;
                        this.getPlans();
                        this.hourCount += newPlan.timeAmount;
                        newPlan = { id: "", taskId: "", timeAmount: 1, description: "" };
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                } finally {

                    this.hideForm(this.hidePlanForm);
                }
            },
            async deletePlan(plan) {
                const param = new URLSearchParams({
                    id: plan.id
                });
                console.log(`Удаление плана: ${plan.id}`);
                try {
                    const response = await fetch(`Plan?${param.toString()}`, {
                        method: "DELETE"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        alert("План удален");
                        this.getEmployeeHours();
                        this.getPlans();
                        this.curPlan = { id: "", taskId: "", timeAmount: 1, description: "" };
                        this.updated = { id: "", taskId: "", timeAmount: 1, description: "" };
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            },
            async updatePlan(updatedPlan) {
                updatedPlan.description = updatedPlan.description.replace(/\n/g, ' ').replace(/\s{2,}/g, ' ');
                const param = new URLSearchParams({
                    id: updatedPlan.id,
                    taskId: updatedPlan.taskId,
                    newTimeAmount: updatedPlan.timeAmount,
                    newDescription: updatedPlan.description
                });
                console.log(`Изменяем план ${updatedPlan.id}`);
                try {
                    const response = await fetch(`Plan?${param.toString()}`, {
                        method: "PUT"
                    });
                    if (!response.ok) {
                        const data = await response.json();
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        this.curPlan = updatedPlan;
                        this.getPlans();
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            },
            async getEmployeeHours() {
                if (this.authorId == "") return;
                const params = new URLSearchParams({
                    id: this.authorId,
                    completionDate: (new Date()).toISOString().split('T')[0]
                });
                try {
                    const response = await fetch(`Employee?${params.toString()}`);
                    const data = await response.json();
                    if (!response.ok) {
                        throw new Error(`Причина: ${data.message}`);
                    }
                    else {
                        
                        this.hourCount = data.total;
                        this.isFixedAuthor = true;
                    }
                } catch (err) {
                    console.error("Ошибка обращения!", err.message);
                }
            }
        },
        mounted() {
            this.getProjects();
            this.getPlans();
        }
    }
</script>


<style scoped>
    .container-1 {
        display: flex;
        flex-direction: column; /* вертикальное расположение блоков */
        align-items: center; /* выравнивание контента по центру по горизонтали */
        justify-content: flex-start; /* или center, если нужно по центру по вертикали */
        flex-wrap: wrap;
        gap: 16px; /* расстояние между блоками проектов */
        width: 90%;
        border: 2px solid #211239;
        border-radius: 10px;
        padding: 20px; /* отступы от краев контейнера (опционально) */
    }

    .container-2 {
        width: 100%;
        max-width: auto; /* максимальная ширина блока (можно изменить под ваш макет) */
        border: 1px solid #ccc; /* границы блока */
        border-radius: 8px; /* скругление углов (опционально) */
        background-color: #fff; /* фон блока */
        cursor: pointer; /* курсор-указатель при наведении */
        transition: all 0.2s ease; /* плавные переходы */
        background: #371d62;
        color: rgb(224, 174, 232)
    }

    ul {
        margin: 0; /* убираем внешние отступы */
        padding: 0; /* убираем внутренние отступы */
        list-style: none;
    }

    li {
        padding: 6px 8px; /* внутренние отступы для каждого элемента */
        border-bottom: 1px solid #eee; /* разделитель между элементами */
        text-align: center;
    }

    .container-2:hover, .container-2.active {
        background: rgb(100, 36, 173);
        cursor: pointer;
    }

    p {
        font-size: 30px;
        font-family: "Pacifico";
        color: #ae91de;
    }

    input {
        width: 100%;
        box-sizing: border-box;
        text-align: center;
        transition: border-color 0.2s;
    }

    textarea {
        width: 90%;
        height: 100px; /* или любая другая высота */
        padding: 15px 7px 2px 4px;
        resize: block;
    }

    .container-plan-1 {
        width: 100%;
        max-width: auto; /* максимальная ширина блока (можно изменить под ваш макет) */
        border: 1px solid #ccc; /* границы блока */
        border-radius: 8px; /* скругление углов (опционально) */
        background-color: #fff; /* фон блока */
        cursor: pointer; /* курсор-указатель при наведении */
        transition: all 0.2s ease; /* плавные переходы */
        background: #371d62;
        color: rgb(224, 174, 232);
    }

    .progress-container {
        height: 20%;
        width: auto;
        border: 1px solid #ccc;
        border-radius: 8px;
        color: rgb(224, 174, 232);
    }

    .progress-indicator {
        display: inline-flex;
        align-items: center;
        gap: 4px;
        padding: 8px 16px;
        border-radius: 8px;
        font-weight: 600;
        font-size: 18px;
        transition: all 0.3s ease;
        color: #251a38;
    }

    .progress-below {
        background: #cfb90b;
        
    }

    .progress-exact {
        background: #67c255;
    }

    .progress-above {
        background: #8e2b2b;
    }
</style>
