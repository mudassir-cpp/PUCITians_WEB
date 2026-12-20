"""Generate original PUCITians class study files and the material catalog."""
from __future__ import annotations

import html
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "App_Data" / "materials"
CATALOG = ROOT / "Data" / "MaterialCatalog.json"

# title -> course key. Labs keep their own key.
TITLES = {
    "Analysis of Algorithms": "ALG",
    "Application of ICT": "ICT",
    "Applications of ICT": "ICT",
    "Applications of ICT Lab": "ICTL",
    "Applications of Information and Communication Technologies": "ICT",
    "Applications of Information and Communication Technologies Lab": "ICTL",
    "Applications of Machine Learning": "AML",
    "Applied Physics": "PHY",
    "Applied Physics Lab": "PHYL",
    "Artificial Intelligence": "AI",
    "Business Process Engineering": "BPE",
    "Calculus and Analytical Geometry": "CAL",
    "Civics and Community Management": "CIV",
    "Cloud Computing": "CLD",
    "Computer Architecture": "CA",
    "Computer Organization and Assembly Language": "COAL",
    "Computer Organization and Assembly Language Lab": "COALL",
    "Computer Vision": "CV",
    "Data Science": "DS",
    "Database Administration and Management": "DBA",
    "Database Systems": "DBS",
    "Database Systems Lab": "DBSL",
    "Digital Logic Design": "DLD",
    "Digital Logic Design Lab": "DLDL",
    "Discrete Structure": "DIS",
    "Entrepreneurship": "ENT",
    "Fehm-e-Quran I": "FEQ1",
    "Fehm-e-Quran III": "FEQ3",
    "Functional English": "ENG",
    "Game Design and Development": "GAME",
    "Human Computer Interaction": "HCI",
    "Ideology and Constitution of Pakistan": "ICP",
    "Information Security": "SEC",
    "Introduction to Economics": "ECO",
    "Introduction to Management": "MGT",
    "Islamic Studies": "ISL",
    "Linear Algebra": "LA",
    "Machine Learning": "ML",
    "Math Deficiency I": "MATH",
    "Mobile Application Development": "MAD",
    "Object Oriented Programming": "OOP",
    "Object Oriented Programming Lab": "OOPL",
    "Pakistan Studies": "PKS",
    "Parallel and Distributed Computing": "PDC",
    "Professional Practices": "PP",
    "Programming Fundamentals": "PF",
    "Programming Fundamentals Lab": "PFL",
    "Quran Translation I": "QT1",
    "Quran Translation III": "QT3",
    "Quran Translation V": "QT5",
    "Quran Translation VII": "QT7",
    "Software Design and Architecture": "SDA",
    "Software Engineering": "SE",
    "Software Requirement Engineering": "SRE",
    "System and Network Administration": "SNA",
    "Technical and Business Writing": "TBW",
    "Theory of Automata and Formal Languages": "TOA",
    "Web Technologies": "WEB",
}

# Each course: name, purpose, topics, notes, practice, revision, weeks
COURSES: dict[str, dict] = {}


def add(key, name, purpose, topics, notes, practice, revision, weeks):
    COURSES[key] = {
        "name": name,
        "purpose": purpose,
        "topics": topics,
        "notes": notes,
        "practice": practice,
        "revision": revision,
        "weeks": weeks,
    }


add(
    "CLS",
    "How classwork works",
    "Every joined class keeps its study files on the Classwork tab. Each file has a fixed code, so the same sheet can be opened from any section of that course.",
    [
        "Classwork lists coded files for the class you opened.",
        "A code such as WEB-02 stays the same in every section of that course.",
        "Stream holds announcements. Grades shows only marks the teacher has shared.",
        "Open a file to read it, then use Download if you want a copy.",
        "A file opens only for a student enrolled in that class, the class teacher, or an admin.",
    ],
    [
        "Start with the course map, then the notes, then the practice sheet. Leave the revision sheet for the day before a quiz.",
        "If a teacher later adds a link, it appears in the same Classwork list with the kind the teacher chose.",
        "These sheets are study guides written for this portal. They are not a substitute for the lecture your teacher is giving this week.",
    ],
    [
        "Open one joined class, switch to Classwork, and open the course map.",
        "Write the four codes from that class in your notebook.",
        "Check that Grades still hides marks the teacher has not shared.",
    ],
    [
        "Where do class files appear?",
        "Who can open a coded file?",
        "What is the difference between Stream, Classwork, and Grades?",
    ],
    ["Join", "Open class", "Classwork", "Read", "Practice", "Revise"],
)

add(
    "WEB",
    "Web Technologies",
    "Web Technologies is about building pages and small apps that a browser can load: structure, style, behaviour, and a server that answers requests.",
    [
        "HTML documents, forms, and semantic structure",
        "CSS layout, responsive pages, and accessible contrast",
        "JavaScript events, the DOM, and fetch",
        "HTTP methods, status codes, cookies, and sessions",
        "Server pages, routing, and validation",
        "A small database-backed page with login",
    ],
    [
        "A browser asks for a URL. The server returns HTML, CSS, JSON, or an error. Learn to read the status code before you change the page.",
        "Keep structure in HTML, appearance in CSS, and behaviour in JavaScript. A form should still make sense if a script fails, and the server must check every field again.",
        "Login is not a hidden link. The server checks the password, starts a session, and refuses pages the signed-in role is not allowed to open.",
        "For this portal, a student sees Classwork only after joining the class. That is the same idea as authorization on any web app.",
    ],
    [
        "Build a page with a heading, a form, and a result area. Validate empty fields in the browser and again as if you were the server.",
        "Make the same page usable at a phone width without horizontal scrolling.",
        "Write the request and response for a login that fails, including the status code you would return.",
        "Sketch the tables for users, classes, and enrollments, and mark which query a student page is allowed to run.",
    ],
    [
        "What is the difference between GET and POST?",
        "Why must the server validate a form that the browser already checked?",
        "What does a session cookie identify?",
        "Name three HTTP status codes and when each one fits.",
        "What should a student be refused if they are not enrolled?",
    ],
    ["HTML", "CSS", "JavaScript", "HTTP", "Server pages", "Auth and data"],
)

add(
    "MAD",
    "Mobile Application Development",
    "Mobile Application Development covers apps that run on a phone: screens, navigation, device limits, and data that survives when the app closes.",
    [
        "App screens, navigation, and state",
        "Lists, forms, and input checks",
        "Local storage and a simple API call",
        "Permissions, offline behaviour, and small screens",
        "Testing on an emulator and on a device",
        "Packaging a debug build",
    ],
    [
        "A phone screen is narrow and the user may lose network in the middle of a task. Design the main path so a failed request shows a message and keeps the typed data.",
        "Navigation should have a clear back path. Do not hide the only way out of a screen.",
        "Ask for a permission only when the feature needs it, and explain why. Store secrets outside the app source.",
        "An emulator is enough for layout. Check touch targets and rotation on a real device before you call a lab finished.",
    ],
    [
        "Sketch three screens for a class timetable app: list, detail, and a saved reminder.",
        "Write the states for one screen: loading, empty, error, and ready.",
        "List the data you would keep locally and the data you would fetch again.",
        "Note one permission the app should not ask for on first launch.",
    ],
    [
        "What should the app do if the network drops during save?",
        "Why is a back path part of navigation design?",
        "What belongs in local storage?",
        "Why test on a real device as well as an emulator?",
        "Where should an API key not be stored?",
    ],
    ["Screens", "Navigation", "Forms", "Storage", "Network", "Device checks"],
)

add(
    "SDA",
    "Software Design and Architecture",
    "Software Design and Architecture is about splitting a system so a change in one part does not force a rewrite of every other part.",
    [
        "Requirements that affect structure",
        "Modules, interfaces, and dependency direction",
        "Layered, client-server, and MVC shapes",
        "Quality attributes: change, performance, security, usability",
        "Diagrams that show responsibility, not every line of code",
        "A design rationale: what you chose and what you rejected",
    ],
    [
        "A design starts from the jobs the system must do and the qualities that matter. A campus portal that hides marks is a security and privacy choice, not only a screen choice.",
        "Point dependencies toward stable rules. A page can call a service. The service should not need to know the page layout.",
        "MVC keeps input, rules, and display apart. The controller decides, the model holds the data, and the view renders.",
        "Write the reason for a split. A diagram without a reason is hard to defend in a viva.",
    ],
    [
        "Draw the layers of a class portal: page, controller, service, and database.",
        "Pick one change, such as adding a new role, and list which layer should absorb it.",
        "Name two quality attributes that conflict in a marks page, and say which one you would protect first.",
        "Write four sentences explaining why materials are opened through a checked route instead of a public folder.",
    ],
    [
        "What is a module boundary?",
        "Why should dependency direction be chosen on purpose?",
        "What does MVC separate?",
        "Name four quality attributes.",
        "What belongs in a design rationale?",
    ],
    ["Drivers", "Modules", "Styles", "MVC", "Qualities", "Rationale"],
)

add(
    "CAL",
    "Calculus and Analytical Geometry",
    "Calculus and Analytical Geometry builds the tools for change and shape: limits, derivatives, integrals, and equations of lines, planes, and curves.",
    [
        "Functions, limits, and continuity",
        "Derivatives and rules of differentiation",
        "Applications: rate, tangent, maxima and minima",
        "Integrals and the area under a curve",
        "Lines, planes, and conic sections",
        "Vectors in the plane and in space",
    ],
    [
        "A limit asks what value a function approaches, even when the function is not defined at that point. Continuity means the limit matches the value.",
        "A derivative is an instantaneous rate. Use it to find a tangent slope, a maximum, or how fast a quantity is changing.",
        "An integral adds small pieces. The definite integral of a positive function is the area between the curve and the axis.",
        "In analytical geometry, write the equation first, then read the intercepts, slope, or centre. Sketch after the algebra, not before.",
    ],
    [
        "Differentiate a product and a quotient, and state the rule you used.",
        "Find the critical points of a simple cubic and say which is a maximum.",
        "Evaluate a definite integral and interpret the result as an area.",
        "Write the equation of a line through two points and a plane through three points.",
    ],
    [
        "When is a function continuous at a point?",
        "What does the derivative measure?",
        "How do you find a local maximum?",
        "What does a definite integral represent for a positive function?",
        "What is the difference between a slope and a direction vector?",
    ],
    ["Limits", "Derivatives", "Applications", "Integrals", "Lines and planes", "Curves and vectors"],
)

add(
    "SEC",
    "Information Security",
    "Information Security is about protecting data and systems: who may read or change something, how identity is checked, and how a failure is contained.",
    [
        "Confidentiality, integrity, and availability",
        "Authentication, authorization, and accounting",
        "Password storage, sessions, and least privilege",
        "Common web risks: injection, broken access, and leaked secrets",
        "Hashing, encryption, and when each one is used",
        "Backup, logging, and incident notes",
    ],
    [
        "Authentication asks who you are. Authorization asks what you may do after that. A logged-in student still must not open another student's marks.",
        "Store a password hash, not the password. A session identifies a login. End the session on logout and do not put a role only in a hidden field.",
        "Hashing checks integrity or stores a password. Encryption hides data that must be read again with a key. Do not use them as if they were the same tool.",
        "Least privilege means a page, a query, and an account get only the access the task needs.",
    ],
    [
        "For a class portal, list three actions a student may take and three they must not.",
        "Write the checks a marks page should make before it returns a score.",
        "Explain why a public file URL is weaker than a route that checks enrollment.",
        "Name one secret that must not be committed to the repository.",
    ],
    [
        "What is the difference between authentication and authorization?",
        "Why are passwords hashed?",
        "What does least privilege mean?",
        "When is encryption the right tool?",
        "What should a log record after a failed login?",
    ],
    ["Goals", "Identity", "Access", "Web risks", "Crypto basics", "Response"],
)

add(
    "ML",
    "Machine Learning",
    "Machine Learning is about programs that improve a prediction from data, and about checking that the prediction still works on cases the model did not train on.",
    [
        "Features, labels, and train or test splits",
        "Regression and classification",
        "Overfitting, underfitting, and validation",
        "Distance, trees, and linear models at a working level",
        "Metrics: accuracy, precision, recall, and error",
        "A small experiment written down so it can be repeated",
    ],
    [
        "Split data before you tune. If the test rows leak into training, the score looks better than the model really is.",
        "Accuracy can hide a weak model when one class is rare. Read precision and recall for the class you care about.",
        "Overfitting means the model memorised the training rows. A simpler model, more data, or a validation check is the usual response.",
        "Write the feature list, the split, the metric, and the result. A score with no record cannot be checked later.",
    ],
    [
        "Take a small table and mark which columns are features and which is the label.",
        "Split the rows and explain why the test rows stay untouched.",
        "Train or hand-compute a nearest-neighbour guess for one new row.",
        "Report one metric and say what mistake it does not show.",
    ],
    [
        "Why is a test set kept aside?",
        "What is overfitting?",
        "When is accuracy a weak metric?",
        "What is the difference between classification and regression?",
        "What should an experiment record include?",
    ],
    ["Data", "Split", "Models", "Fit", "Metrics", "Report"],
)

add(
    "QT5",
    "Quran Translation V",
    "Quran Translation V is a reading course. Prepare each assigned passage by reading carefully, noting key words, and writing the meaning in your own words after class.",
    [
        "Read the assigned passage before class",
        "Note repeated words and the surrounding verses",
        "Listen to the teacher's explanation of context",
        "Write a short meaning in your own words",
        "Revise the passages named for the quiz",
        "Keep questions for class instead of guessing a ruling",
    ],
    [
        "Read the passage slowly once for flow and once for words you do not yet know. Mark those words and ask in class.",
        "A translation class tests understanding of the assigned text and the explanation given in lectures. Your notes should follow the teacher's wording of the lesson.",
        "Do not treat a short class note as a complete commentary. If a point is unclear, write the question and bring it back.",
        "Revise by covering the translation and recalling the meaning, then checking against your class notes.",
    ],
    [
        "Before the next class, list the assigned verses and five words to ask about.",
        "After class, write a half-page meaning of the passage without looking at the notes, then correct it.",
        "Make a revision list of the passages your teacher named for assessment.",
    ],
    [
        "Which passage is assigned for this week?",
        "Which words did the lecture explain?",
        "Can you state the meaning of the passage in your own words?",
        "Which questions are still open for the teacher?",
    ],
    ["Read", "Words", "Class", "Meaning", "Questions", "Revise"],
)

# Remaining courses are filled below by the compact table.
TABLE = r'''
ALG|Analysis of Algorithms|Analysis of Algorithms asks how the cost of a method grows when the input grows, and how to choose a method that stays practical.|Asymptotic notation and growth rates|Recurrences and divide and conquer|Sorting and searching costs|Greedy choice and when it fails|Dynamic programming tables|Graph traversal and shortest paths|Count the dominant step before you code. A nested loop over n items is not the same cost as one pass.|Big O describes an upper growth rate. It hides constants, so two linear methods can still differ in practice.|A greedy method needs an argument that a local choice stays safe. If you cannot give that argument, try dynamic programming or a counterexample.|Draw the recursion tree or the table. The picture often shows the repeated work that the analysis is counting.|State the input size and the operation you counted for binary search.|Give a recurrence for merge sort and the growth rate it leads to.|Show one greedy choice that fails on a small counterexample.|Fill a small dynamic programming table by hand.|What does O(n log n) say, and what does it leave out?|When is a greedy algorithm justified?|What repeated subproblem does dynamic programming store?|Why is worst-case cost different from best-case cost?|What does a shortest-path algorithm need from the graph?|Growth|Recurrences|Sorting|Greedy|Dynamic programming|Graphs
ICT|Applications of ICT|Applications of ICT covers everyday computing: files, documents, sheets, networks, and safe use of online services.|Files, folders, and backups|Documents, sheets, and slides|Email, search, and credible sources|Spreadsheets, formulas, and charts|Networks, accounts, and passwords|Privacy, plagiarism, and safe sharing|Name files so a lab partner can find last week's work. Keep a backup that is not only on the same disk.|A spreadsheet formula should use cell references, so a change in one input updates the result.|Search results are not automatically reliable. Note the author, the date, and whether the page is the original source.|A shared link can expose more than you meant. Check who can open it before you send it.|Organise a folder for one course with lectures, labs, and submissions.|Build a sheet that totals marks with a formula and a chart.|Write a short note that cites two sources and says why you trust them.|List three checks before you share a class file.|What belongs in a backup?|Why use cell references in a formula?|How do you judge a web source?|What should you check before sharing a link?|What is the difference between a password and a shared file permission?|Files|Documents|Search|Sheets|Accounts|Safe sharing
ICTL|Applications of ICT Lab|The ICT lab is practice: produce a correct file, check it, and submit the format the teacher asked for.|Folder setup and file names|Document formatting|Spreadsheet formulas|Charts from a clean table|Slides with a readable layout|Export and submission checks|Do the lab in order. A chart made from an unsorted or mistyped table will look finished and still be wrong.|Use styles for headings instead of manual font changes, so the document stays consistent.|Before submission, open the exported file and confirm the name, the formulas, and the page count.|Keep the source file as well as the PDF if the teacher asked for both.|Create the lab folder and the required file names.|Enter a small table and compute total and average with formulas.|Make one chart and one slide that states the result in a sentence.|Export, reopen, and tick a submission checklist.|Did the exported file open?|Do the formulas still calculate?|Are headings styled, rather than only enlarged?|Is the file name the one the lab asked for?|Did you keep a copy?|Setup|Document|Sheet|Chart|Slides|Submit
AML|Applications of Machine Learning|Applications of Machine Learning takes a real question, prepares the data, fits a model, and reports whether the result is usable.|Choosing a question the data can answer|Cleaning missing and inconsistent rows|Feature choices and leakage|A baseline model before a complex one|Error analysis on wrong predictions|A short report of data, method, and limit|Start with a baseline, such as always predicting the majority class. A new model has to beat that baseline on held-out rows.|Leakage happens when a feature already contains the answer, or when future data slips into training.|Look at the wrong predictions. They show whether the data, the label, or the model is the problem.|Report the limit of the dataset. A campus sample may not describe every student.|Write the question, the label, and the baseline.|Clean a small table and record every row you dropped and why.|Fit one simple model and compare it with the baseline.|List three wrong predictions and a likely reason for each.|What is a baseline?|What is data leakage?|Why inspect wrong predictions?|What must a short ML report include?|When is a higher score still not usable?|Question|Clean|Baseline|Model|Errors|Report
PHY|Applied Physics|Applied Physics connects measurement and physical laws to devices: motion, electricity, waves, and the uncertainty in a reading.|Units, measurement, and uncertainty|Motion, force, and energy|Electric charge, current, and circuits|Magnetism and simple devices|Waves, sound, and light|Reading a graph from experimental data|Write the unit with every measured value. A number without a unit cannot be checked.|Uncertainty comes from the instrument and from repeating the reading. Report both the value and a sensible precision.|In a circuit, trace current and label voltage across each part. Kirchhoff's rules are bookkeeping for charge and energy.|A graph should label axes and units. The slope is often the physical quantity the lab wants.|Convert three measurements and keep the units visible.|Solve a constant-acceleration problem and state the known values first.|Compute current and voltage in a series and a parallel circuit.|Read a slope from a lab graph and state its unit.|What is the difference between precision and uncertainty?|When is mechanical energy conserved?|What does Ohm's law relate?|What do the axes of a lab graph need?|Why repeat a measurement?|Units|Motion|Energy|Circuits|Waves|Graphs
PHYL|Applied Physics Lab|The physics lab is a measured result: apparatus, readings, uncertainty, and a conclusion that matches the data.|Lab safety and apparatus check|Recording raw readings|Repeated measurements|Tables, graphs, and slope|Comparing the result with the accepted value|A short lab conclusion|Record raw readings before you calculate. If a calculation is wrong, the raw table still lets you repair it.|Do not erase an outlier without a note. Say why a reading was rejected.|The conclusion should say whether the result agrees with the expected value within the uncertainty.|Write the apparatus list so the experiment can be repeated.|Draw the apparatus and list the quantities you will measure.|Take repeated readings and compute a mean.|Plot the graph and find the slope with units.|Write a conclusion that mentions uncertainty.|Were raw readings recorded first?|Are units on the table and the graph?|Does the conclusion match the data?|Was an unusual reading explained?|Can another student repeat the setup from your notes?|Safety|Readings|Repeat|Graph|Compare|Conclude
AI|Artificial Intelligence|Artificial Intelligence studies agents that search, reason, and decide, including the limits of those methods.|Agents, environments, and goals|Uninformed and informed search|Heuristics and admissibility|Knowledge representation and logic|Uncertainty and simple probability|A clear limit: what the agent cannot know|A search problem needs a state, actions, a goal test, and a path cost. Write those four before choosing an algorithm.|A heuristic estimates the remaining cost. If it never overestimates, A* can still find an optimal path under the usual conditions.|Logic is useful when the rules are crisp. Probability is useful when the evidence is partial.|State the limit of the system. An agent that searches a maze is not thereby able to explain a moral choice.|Define states and actions for a small routing problem.|Trace breadth-first search and uniform-cost search on the same graph.|Give an admissible heuristic and one that is not.|Write two rules in logic and one uncertain fact as a probability.|What four parts define a search problem?|What makes a heuristic admissible?|When is logic a poor fit?|What is the difference between an agent and its environment?|Why should an AI report state its limit?|Agents|Search|Heuristics|Logic|Uncertainty|Limits
BPE|Business Process Engineering|Business Process Engineering looks at how work moves through an organisation, where it waits, and how a process can be redesigned without losing control.|Process, role, and handoff|As-is maps and bottlenecks|Cycle time, waiting time, and rework|To-be design and controls|Information the process needs|A change that staff can actually follow|Map the current process before proposing a new one. A missing handoff is often the real delay.|Separate work time from waiting time. A task that takes ten minutes can still take three days to finish.|A redesign needs a control: who checks the result, and what happens when the check fails.|Keep the new process understandable to the people who will run it.|Map one campus process, such as a leave request, with roles and handoffs.|Mark the longest wait and one rework loop.|Propose a shorter path and the check that keeps it safe.|List the data each step must record.|What is a handoff?|Why map the as-is process first?|What is the difference between work time and cycle time?|What control should a redesigned step keep?|Who has to be able to follow the new process?|Map|Measure|Bottleneck|Redesign|Control|Adopt
CIV|Civics and Community Management|Civics and Community Management is about civic responsibility, local institutions, and running a small community activity with a clear plan.|Rights, duties, and civic participation|Local government and public services|Community needs and stakeholders|Planning a small community activity|Volunteer roles, budget, and safety|Reporting what was done and what remains|A community activity starts from a need you can describe, not from a slogan.|Name the people affected, the permission required, and the person responsible for safety.|A budget and a role list keep the work from depending on one volunteer.|The report should say what changed and what is still open.|Identify one local need and the people it affects.|Write a one-page plan with roles, date, and permission.|List safety and budget items.|Draft a short report outline for after the activity.|What is a civic duty in this course's sense?|Who is a stakeholder?|Why is permission part of planning?|What should a community report include?|How do you keep a volunteer role clear?|Need|Institutions|Plan|Roles|Safety|Report
CLD|Cloud Computing|Cloud Computing covers rented computing: virtual machines, storage, networks, and services that scale without buying the hardware yourself.|Service models and deployment models|Virtual machines, containers, and images|Object storage and databases as services|Identity, regions, and networking basics|Scaling, monitoring, and cost|Shared responsibility for security|The provider secures the building and the host platform. You still secure accounts, data, and the configuration you choose.|Pick a region, a size, and a backup plan before you deploy. Cost follows running resources, including forgotten disks.|A container image should be rebuildable from a file. Do not treat a hand-edited server as the only copy.|Monitor the service. A deployment that nobody watches fails quietly.|Compare one task as a virtual machine and as a managed service.|List the resources that would keep costing money after a demo.|Write who is responsible for the OS, the app, and the data.|Name two metrics you would watch after deploy.|What is the shared responsibility model?|What is the difference between a virtual machine and a container?|Why does region choice matter?|What should be monitored after deploy?|Which resources still cost money when idle?|Models|Compute|Storage|Identity|Scale|Cost
CA|Computer Architecture|Computer Architecture studies how a processor is organised: instructions, datapath, memory hierarchy, and the choices that make programs faster or slower.|Instruction set and the fetch cycle|Registers, ALU, and datapath|Pipelining and hazards|Cache, locality, and memory hierarchy|Performance: latency, throughput, and benchmarks|Input, output, and interrupts|A program's speed depends on the instruction mix and on memory, not only on clock rate.|A cache helps when the next access is near a recent one. A scattered access pattern misses and waits for memory.|Pipelining overlaps stages. A hazard is a case where the next instruction cannot proceed without a stall or a forward.|Measure performance with a stated benchmark and a stated machine. A single number without those is incomplete.|Trace fetch, decode, and execute for three instructions.|Show a data hazard in a short pipeline and one way to handle it.|Explain a cache hit and a cache miss for a small loop.|Name the memory levels from registers to disk and what each one trades.|What happens in the fetch cycle?|Why does cache locality matter?|What is a pipeline hazard?|What is the difference between latency and throughput?|Why must a benchmark name the machine?|Instructions|Datapath|Pipeline|Cache|Performance|IO
COAL|Computer Organization and Assembly Language|Computer Organization and Assembly Language shows the machine under a high-level program: registers, memory, instructions, and the calling of procedures.|Number systems and data representation|Registers, memory, and addressing modes|Assembly instructions for move, arithmetic, and jump|Flags, branches, and loops|Procedures, stack, and calling|Relating a small C fragment to assembly|Read an instruction by naming the operands and the addressing mode. Most mistakes are operand mistakes.|A branch depends on flags set by an earlier instruction. Trace the flags, not only the jump.|The stack holds return addresses and saved registers. A procedure that forgets to restore them breaks the caller.|Translate a tiny loop to assembly, then walk it with sample register values.|Convert values among binary, decimal, and hexadecimal.|Trace a loop in assembly for three iterations.|Write a procedure that uses the stack and returns a value.|Mark which registers a caller must assume may change, using the convention your lab uses.|What is an addressing mode?|What do flags record?|Why does a procedure use the stack?|What is the difference between a register and a memory operand?|How do you check an assembly loop?|Numbers|Registers|Instructions|Branches|Stack|Translation
COALL|Computer Organization and Assembly Language Lab|The assembly lab is a traced program: assemble, run, inspect registers, and show that the result matches the expected value.|Toolchain and project setup|Assembling and fixing errors|Register and memory inspection|Loops and branches in the debugger|Procedures and the stack window|Lab record of input, trace, and output|Assemble early. A syntax error is cheaper to fix before you write the next twenty lines.|Step through the first run. Watching registers change is the point of the lab.|Keep a trace table for at least one test input.|Submit the source and the observed output, not only a screenshot description.|Assemble a minimal program and note the output.|Trace one loop in the debugger and fill a register table.|Add a procedure and confirm the return address on the stack.|Record input, output, and one bug you fixed.|Did the program assemble cleanly?|Does the trace match the registers?|Was the stack balanced after the call?|Is the test input written in the record?|Can the result be reproduced?|Setup|Assemble|Trace|Loop|Procedure|Record
CV|Computer Vision|Computer Vision turns images into measurements and decisions: pixels, filters, features, and a careful check of failure cases.|Pixels, colour, and image sampling|Filters, edges, and noise|Features, corners, and matching|Segmentation and simple detection|Camera assumptions and calibration at an introductory level|Evaluating a vision result on cases it finds hard|An image is an array of samples. Resizing, colour conversion, and compression all change those samples.|A filter can reduce noise and also erase a thin edge. Say which one the task can afford.|A detector that works on a clean demo image may fail in low light or clutter. Test those cases on purpose.|Report false accepts and misses, not only the successful example.|Load an image and describe its size, channels, and value range.|Apply a smoothing filter and an edge filter, and compare the result.|Mark features that stay stable after a small brightness change.|List three failure images for a detector you describe.|What is a pixel sample?|Why can smoothing hurt edge detection?|What should a vision test set include?|What is the difference between segmentation and detection?|Why report misses as well as hits?|Images|Filters|Features|Detection|Camera|Evaluation
DS|Data Science|Data Science is a cycle: ask a question, collect and clean data, explore it, model it if needed, and explain the result without overstating it.|Question, population, and sample|Tables, types, and missing values|Cleaning and documented changes|Exploratory plots and summary statistics|A simple model or comparison|A conclusion that matches the evidence|Write the question before the plot. A chart made first often answers a different question.|Record every cleaning rule. Dropping rows silently changes the population.|A plot should have a title, labelled axes, and units. The sentence under the plot should say what the reader should notice.|Do not claim a cause from a correlation unless the study design supports it.|Write one question and the table that could answer it.|Clean a small messy table and list the rules.|Make one summary and one plot.|Write a conclusion of four sentences that includes a limit.|What is the difference between a sample and a population?|Why document cleaning?|What must a plot label?|When is a correlation not a cause?|What limit should a conclusion include?|Question|Clean|Explore|Model|Explain|Limit
DBA|Database Administration and Management|Database Administration and Management covers keeping a database available, correct, and recoverable: users, backups, performance, and change control.|Users, roles, and privileges|Backups, restore tests, and logs|Indexes and slow queries|Transactions, locking, and isolation|Schema change and migration|Monitoring and capacity|A backup that has never been restored is not yet a backup. Practise the restore.|Grant the least privilege a job needs. An application account should not be a database administrator.|An index speeds a selective lookup and slows careless writes. Add it for a measured query, then check the plan.|A schema change needs a script, a rollback idea, and a time when users can tolerate it.|List roles for admin, teacher, and the app, and the rights each one needs.|Write a backup and restore checklist.|Take one slow query and say whether an index fits.|Draft a migration note for adding a column.|Why test a restore?|What is least privilege for a database account?|When can an index hurt?|What should a migration note include?|What is the difference between a log and a backup?|Access|Backup|Indexes|Transactions|Change|Monitor
DBS|Database Systems|Database Systems is about storing facts so they can be queried without contradiction: modelling, SQL, keys, and transactions.|Entities, relationships, and keys|Normalisation and update anomalies|SQL select, join, group, and subquery|Constraints and referential integrity|Transactions and concurrent updates|A schema that matches the questions the app asks|Start from the questions. A table that cannot answer a real query will be patched later with duplicate data.|A primary key identifies a row. A foreign key keeps a reference from pointing at a missing row.|Normalise until one fact is stored once, then stop before the schema becomes unusable for the actual queries.|A transaction groups updates that must succeed or fail together.|Draw entities for students, classes, and enrollments.|Write SQL for enrolled students in one class, including a join.|Find a repeating group and show the normalised tables.|Write a transaction for moving a mark and explain rollback.|What does a foreign key protect?|What anomaly does normalisation remove?|When do you need a join?|What does a transaction guarantee?|Why start a schema from the queries?|Model|Keys|SQL|Normalise|Transactions|Schema
DBSL|Database Systems Lab|The database lab is a working schema: create tables, load rows, query them, and show that constraints reject bad data.|Schema script and keys|Sample data and constraints|Select, join, and aggregate queries|Updates inside a transaction|A rejected insert that proves a constraint|Lab record of script and results|Run the create script on an empty database so the lab can be repeated.|Insert one bad row on purpose and keep the error. That is evidence the constraint works.|Write queries that match the lab questions, then check the row count.|Save the script. A database that exists only on one lab machine is not a submission.|Create the tables and keys from the lab brief.|Load sample rows and show one rejected insert.|Write the required joins and aggregates.|Commit one transaction and roll back another.|Did the script run from empty?|Did the constraint reject the bad row?|Do the query results match the question?|Was rollback demonstrated?|Is the script saved with the results?|Create|Load|Query|Constrain|Transact|Record
DLD|Digital Logic Design|Digital Logic Design builds circuits from gates: Boolean algebra, combinational blocks, and sequential storage.|Number systems and Boolean algebra|Gates, truth tables, and simplification|Karnaugh maps and universal gates|Adders, multiplexers, and decoders|Latches, flip-flops, and registers|Counters and a simple state sequence|A truth table is the contract. Simplify only after the table is correct.|A Karnaugh map groups adjacent ones. A missed group leaves extra gates.|Combinational logic has no memory. Sequential logic depends on the previous state and the clock.|Draw the timing of a flip-flop for a short input sequence, including the clock edge.|Write the truth table for a 2-bit comparator or a majority circuit.|Simplify one expression with a Karnaugh map.|Build a multiplexer function from gates.|Trace a 2-bit counter for four clock edges.|What does a truth table specify?|What is the difference between combinational and sequential logic?|Why do clock edges matter?|What does a multiplexer select?|When is a Karnaugh grouping invalid?|Algebra|Gates|Simplify|Blocks|Flip-flops|Counters
DLDL|Digital Logic Design Lab|The logic lab checks a circuit: design, implement, apply inputs, and record the outputs against the truth table.|Breadboard or simulator setup|Gate wiring and pin checks|Combinational circuit test|Flip-flop and clock test|Recording expected and observed outputs|A fault note when a row fails|Test every row of the truth table, not only the row that already worked.|If an output is wrong, check power, ground, and the pin, then the logic.|For sequential circuits, record the state before and after the clock edge.|Write the fault and the fix in the lab record.|Build or simulate one combinational circuit.|Fill expected and observed outputs for every input.|Add a flip-flop and record two clock edges.|Note one fault and how you found it.|Were all truth-table rows tested?|Were power and ground checked?|Does the sequential record include the clock edge?|Was a fault written down?|Can the circuit be rebuilt from the diagram?|Setup|Wire|Combinational|Sequential|Compare|Fault
DIS|Discrete Structure|Discrete Structure supplies the language of computing: logic, sets, proofs, relations, counting, and graphs.|Propositions, predicates, and truth|Sets, functions, and relations|Proof methods, including induction|Counting, permutations, and combinations|Graphs, trees, and paths|Recurrences at an introductory level|A proof should state the claim, the method, and each step that uses a definition.|Induction needs a base case and a step that assumes the claim for one size and proves the next.|A function must assign each input exactly one output. Check that before calling a rule a function.|In a graph, say whether edges are directed and whether a path may repeat a vertex.|Translate three English claims into logic.|Prove a small statement by induction.|Decide whether a given relation is reflexive, symmetric, and transitive.|Count the paths or combinations in a short problem and state the rule.|What must an induction proof include?|When is a relation an equivalence?|What is the difference between a permutation and a combination?|What makes a rule a function?|Why does a graph problem state whether edges are directed?|Logic|Sets|Proof|Counting|Relations|Graphs
ENT|Entrepreneurship|Entrepreneurship is the practice of testing a real problem, a possible offer, and whether someone will use or pay for it.|Problem, user, and current workaround|Value proposition and early customer|Cost, price, and a simple cash view|A small experiment before a large build|Pitch: problem, offer, evidence, and ask|Risk, ethics, and honest claims|Talk to the user before building the full product. A liked idea is not yet a tested need.|An experiment should have a pass mark decided in advance.|A pitch that hides the cost or the risk is not ready.|Do not claim users, revenue, or partners you do not have.|Write the problem and the workaround people use today.|Name one user and one interview question.|Design a one-week experiment and a pass mark.|Draft a five-line pitch with evidence and an ask.|What makes a problem worth testing?|Why set a pass mark before the experiment?|What belongs in a simple cash view?|What should a pitch not claim?|Why talk to users before a large build?|Problem|User|Offer|Experiment|Numbers|Pitch
FEQ1|Fehm-e-Quran I|Fehm-e-Quran I is an introductory reading course. Prepare the assigned passages, follow the class explanation, and revise in your own words.|Read the assigned passage before class|Note words explained in the lecture|Write the meaning after class|Keep questions for the teacher|Revise named passages|Respect the text and the class method|Read the assigned passage before class so the lecture is a second hearing, not the first.|Write the meaning in your own words after class, then correct it from your notes.|If a point is unclear, ask. Do not fill the gap with a guess.|Revise the passages the teacher names for assessment.|List this week's assigned passage and the words to ask about.|After class, write a short meaning and correct it.|Make a revision list from the teacher's announcement.|Bring one open question to the next class.|Which passage is assigned?|Which words did the lecture explain?|Can you state the meaning in your own words?|Which questions are still open?|Which passages are named for revision?|Read|Listen|Write|Ask|Revise|Prepare
FEQ3|Fehm-e-Quran III|Fehm-e-Quran III continues the reading course. The habit is the same: prepare, listen, write the meaning, and revise the named passages.|Prepare the assigned passage|Track themes the lecture connects|Write a clearer meaning than last term|Ask about context the teacher raises|Revise for the announced assessment|Keep class notes separate from outside guesses|Preparation matters more as the passages get longer. Mark the verses before class.|When the lecture connects a theme across verses, write that connection in one sentence.|Correct your own-words meaning against the class notes the same day.|Revise from the named list, not from a random selection.|Prepare the assigned verses and mark unfamiliar words.|Write the theme connection the lecture made.|Correct your meaning the same day.|Update the revision list after the assessment announcement.|Which verses are assigned this week?|What theme did the lecture connect?|Does your written meaning match the class notes?|What is still unclear?|Which passages are on the revision list?|Prepare|Theme|Meaning|Ask|Revise|Assess
ENG|Functional English|Functional English builds clear academic and everyday English: reading, paragraph writing, grammar in use, and spoken explanation.|Reading for main idea and detail|Sentence control and common errors|Paragraphs with a topic sentence|Formal email and short reports|Listening and spoken explanation|Editing your own draft|A paragraph needs one main point. Supporting sentences should serve that point.|Edit for subject-verb agreement, articles, and tense before you edit for style.|A formal email states the purpose in the first lines and ends with the action you need.|Read the draft aloud. Many errors are easier to hear than to see.|Write a paragraph with a topic sentence on a campus topic.|Edit a short draft for agreement and tense.|Draft a formal email requesting a lab extension, without inventing a false reason.|Summarise a short passage in four sentences.|What is a topic sentence?|Which errors should an edit pass catch first?|What should a formal email state early?|How do you summarise without copying?|Why read a draft aloud?|Read|Sentence|Paragraph|Email|Speak|Edit
GAME|Game Design and Development|Game Design and Development covers a playable loop: rules, feedback, level, and a build that someone else can try.|Player goal, rules, and fail state|Core loop and feedback|Level layout and difficulty|Game state, input, and collision|Playtesting and observed problems|Scope that can be finished|A game needs a goal and a way to fail or finish. Without that, the player cannot tell whether a choice mattered.|Feedback should be immediate: the player sees or hears the result of an action.|Playtest with someone who did not build the game. Watch where they get stuck, and do not explain during the first try.|Keep the first version small enough to finish.|Write the goal, the rules, and the fail state of a small game.|Sketch one level and mark the first challenge.|List the states the game must store.|Write three observations from a playtest, including one confusion.|What is a core loop?|Why does a game need a fail state?|What should feedback tell the player?|Why watch a playtest without explaining?|What does scope control protect?|Goal|Loop|Level|State|Playtest|Scope
HCI|Human Computer Interaction|Human Computer Interaction studies how people use an interface: tasks, errors, feedback, and designs that can be checked with users.|User, task, and context|Affordances, feedback, and consistency|Layout, navigation, and error messages|Accessibility: contrast, labels, and keyboard|Prototypes and usability checks|Ethics of dark patterns and consent|Design for the task the user came to do. A decorative screen that hides the next step is a usability failure.|An error message should say what happened and what to do next.|Check contrast, labels, and keyboard access. These are part of the interface, not an extra.|A usability check records what the user did, not what you hoped they would do.|Name the user and the task for a class portal page.|Sketch the page and mark the primary action.|Write one error message for a failed join code.|Run a short check with one user and record two problems.|What is the difference between a user and a task?|What should an error message include?|Why is consistency a usability property?|Name three accessibility checks.|What is a dark pattern?|Task|Feedback|Layout|Access|Prototype|Ethics
ICP|Ideology and Constitution of Pakistan|Ideology and Constitution of Pakistan studies the ideas behind the state and the constitutional structure: rights, institutions, and how power is organised.|The ideological basis discussed in the course|Constitutional development at the level taught in class|Fundamental rights and duties|Parliament, executive, and judiciary|Federal structure and amendment|Reading a constitutional question from the assigned text|Study from the assigned text and the lecture. This sheet is a revision method, not a replacement for that text.|Separate a historical event, a constitutional article, and your own opinion. The quiz usually asks for the first two.|When you revise an institution, note its composition and its main function.|If two accounts differ, ask the teacher which one the course follows.|List the lecture topics named for the next quiz.|For each institution, write composition and function in two lines.|Write three fundamental rights named in the course and one duty.|Mark one point that still needs the teacher's explanation.|Which text is assigned for this topic?|What is the function of the institution named in class?|Which rights did the lecture emphasise?|How is an amendment described in the course?|Which point should you ask about?|Ideas|History|Rights|Institutions|Federation|Revise
ECO|Introduction to Economics|Introduction to Economics studies choice under scarcity: demand, supply, markets, and the measures used to describe an economy.|Scarcity, choice, and opportunity cost|Demand, supply, and equilibrium|Elasticity and market response|Costs, firms, and market structure|Money, inflation, and unemployment|Reading a simple economic graph|Opportunity cost is the next best alternative given up, not every alternative at once.|A demand curve slopes down for the usual case because a higher price reduces quantity demanded, other things held constant.|A shift of the curve is not the same as a movement along the curve. Name which variable changed.|Read the axes before you interpret a graph.|State the opportunity cost of one study hour with a concrete alternative.|Draw demand and supply and mark equilibrium.|Show the effect of a supply decrease on price and quantity.|Explain one difference between a movement along demand and a shift.|What is opportunity cost?|What holds demand constant along a demand curve?|What is equilibrium?|What does elasticity measure?|Why must a graph's axes be read first?|Scarcity|Demand|Supply|Firms|Macro basics|Graphs
MGT|Introduction to Management|Introduction to Management covers how organisations plan, organise, lead, and control work.|Planning, goals, and priorities|Organisation structure and roles|Leadership and motivation|Teams, communication, and conflict|Control: standards, measures, and correction|Ethics and responsibility in decisions|A goal that cannot be checked will not guide the week. Write what done looks like.|Structure assigns roles. A task with two owners and no decision rule will stall.|Control compares the result with the standard and then corrects. Measurement without correction is only a report.|A management choice should name who is affected.|Write a goal for a semester project with a checkable finish.|Sketch a small team structure and one decision rule.|Name a motivation approach and its limit.|Describe a control loop for missed lab deadlines.|What are the basic management functions taught in this course?|Why must a goal be checkable?|What does organisation structure assign?|What is the difference between a measure and a control?|Who should a decision name as affected?|Plan|Organise|Lead|Teams|Control|Ethics
ISL|Islamic Studies|Islamic Studies covers the beliefs, worship, ethics, and historical topics assigned by the course, studied from the class text and lecture.|Beliefs and worship as taught in the course|Ethics and personal conduct|Seerah and historical topics on the syllabus|Social teachings named in the lectures|Revision from the assigned readings|Questions taken back to the teacher|Follow the assigned readings and the lecture. This sheet helps you organise revision; it does not replace the course text.|Write each topic as a short note: the point, the evidence the lecture used, and one question.|Keep worship and ethics topics in the wording your teacher used, especially where the class distinguished schools of practice.|Revise the topics named for assessment.|List the syllabus topics for the next quiz.|Write a short note for each topic from your class text.|Mark evidence the lecture used.|Bring unresolved questions to class.|Which readings are assigned?|Which topics are named for the quiz?|Can you restate the lecture point without changing it?|Which questions need the teacher?|Did you revise from the class text?|Belief|Worship|Ethics|History|Society|Revise
LA|Linear Algebra|Linear Algebra studies vectors, matrices, and linear systems: solving equations, understanding span, and reading a transformation.|Vectors, matrices, and operations|Linear systems and row reduction|Rank, independence, and span|Determinants and inverses|Eigenvalues at an introductory level|Linear transformations and their matrices|Row reduction solves a system and also shows whether the solution is unique, infinite, or missing.|Independent vectors do not carry redundant directions. Span is the set of combinations you can make from them.|An inverse exists when the transformation can be undone. A zero determinant is a warning that it cannot.|Check a solution by substituting it back into the original system.|Row-reduce a 3 by 3 system and state the solution type.|Decide whether three vectors are independent.|Compute a determinant and say whether the inverse exists.|Apply a matrix to a vector and describe the geometric effect in the plane.|What does row reduction reveal about a system?|What is span?|When does a matrix fail to have an inverse?|What does an eigenvector keep?|Why substitute a solution back?|Vectors|Systems|Rank|Inverses|Eigenvalues|Transformations
MATH|Math Deficiency I|Math Deficiency I rebuilds the algebra and arithmetic the later courses assume: equations, functions, graphs, and careful calculation.|Fractions, exponents, and algebraic simplification|Linear and quadratic equations|Functions, domain, and graphs|Inequalities and absolute value|Basic trigonometry and geometry facts|Checking an answer by substitution|Write each algebra step. A skipped step is where the sign error hides.|State the domain before you simplify a rational expression.|A quadratic can have two roots, one root, or none in the reals. Check the discriminant.|Substitute the answer back. An unchecked root may have been introduced by squaring.|Simplify an expression and state any restriction.|Solve a linear equation and a quadratic, and check both.|Sketch a line and a parabola from their equations.|Solve one inequality and write the solution in interval form.|Why must a rational expression state restrictions?|How do you check a root?|What does the discriminant tell you?|What is the domain of a function?|Why write each algebra step?|Arithmetic|Equations|Functions|Graphs|Inequalities|Check
OOP|Object Oriented Programming|Object Oriented Programming organises a program around types that hold data and the operations that protect that data.|Classes, objects, and encapsulation|Constructors and invariants|Inheritance and substitution|Polymorphism and interfaces|Composition over a deep hierarchy|Exceptions and simple class design|A class should protect its invariant. Setters that accept any value give away the point of encapsulation.|Inheritance is for a genuine is-a relationship. If the new type only wants the code, composition is usually safer.|Polymorphism lets a caller use a common interface without knowing the exact subclass.|Write a small class, use it, and then try to break its invariant from outside.|Design a class with private fields and a constructor that rejects bad input.|Add a method and show that invalid input cannot be stored.|Replace one inheritance link with composition and say why.|Call two subclasses through one interface.|What is an invariant?|When is inheritance the wrong tool?|What does polymorphism let the caller ignore?|Why keep fields private?|How do you test that encapsulation holds?|Classes|Constructors|Inheritance|Polymorphism|Composition|Design
OOPL|Object Oriented Programming Lab|The OOP lab is a small working program: classes, a driver, tests of invalid input, and a short design note.|Project setup and class files|Constructors and encapsulation|Collections of objects|Inheritance or composition as the lab requires|Handling invalid input|Lab record and sample run|Compile after each class you add. A large first compile hides which class broke.|Test invalid input, not only the happy path.|Keep the driver small. Rules belong in the classes.|Submit source, a sample run, and the design note the lab asks for.|Create the project and the first class.|Add validation and show a rejected input.|Store several objects and print them.|Record input, output, and one design choice.|Does the project compile?|Can invalid input still be stored?|Is the sample run included?|Are rules inside the classes?|Is the design choice written down?|Setup|Class|Validate|Collection|Run|Record
PKS|Pakistan Studies|Pakistan Studies covers the historical, geographical, and social topics assigned by the course, revised from the class text and lecture.|Historical topics on the syllabus|Geography and resources as taught|Society, culture, and national institutions|Assigned readings and lecture notes|Timeline revision|Questions for the teacher|Use the course text and lecture notes as the source for names, dates, and interpretations.|A timeline helps when the quiz asks for sequence. Add the cause the lecture gave, not only the date.|Separate a fact from a comment. Write both, and label the comment as your note.|Ask when two readings differ.|List the syllabus topics for the quiz.|Build a timeline for one assigned period.|Write a short note on one geography or society topic from the lecture.|Mark one disagreement or unclear point to ask about.|Which readings are assigned?|Can you place the events in order?|What cause did the lecture give?|Which facts come from the class text?|What will you ask the teacher?|History|Geography|Society|Readings|Timeline|Ask
PDC|Parallel and Distributed Computing|Parallel and Distributed Computing studies work split across processors or machines, and the costs of communication, coordination, and failure.|Processes, threads, and tasks|Speedup, efficiency, and Amdahl's limit|Shared memory and message passing|Race conditions and synchronisation|Distribution, latency, and partial failure|A simple parallel design with a measured result|Speedup is limited by the part of the work that stays serial. Measure that part before promising a large gain.|A race condition happens when the result depends on timing. Shared updates need a lock or a design that avoids sharing.|In a distributed system, a machine can fail while others continue. The design must say what happens then.|Compare a parallel run with a correct serial result, not only with a faster clock.|Split a sum across workers and say how the partial results combine.|Show a race on a shared counter and one fix.|Estimate speedup when 20 percent of the work is serial.|Name one failure a distributed program must handle.|What limits speedup?|What is a race condition?|What is the difference between shared memory and message passing?|Why compare with a serial result?|What is partial failure?|Split|Speedup|Sharing|Sync|Distribute|Measure
PP|Professional Practices|Professional Practices covers ethical and legal duties of computing work: honesty, privacy, intellectual property, and professional conduct.|Codes of ethics and professional duty|Privacy and responsible handling of data|Intellectual property and plagiarism|Contracts, liability, and public safety|Whistleblowing and conflict of interest|Writing a short ethical analysis|State the facts, the people affected, the duty, and the options. A slogan is not an analysis.|Using another person's code, text, or data without the allowed permission is a professional failure even if the file was easy to download.|Privacy means collecting only what the task needs and not exposing it to people outside that task.|A conflict of interest should be declared.|Analyse a short case: a developer finds personal data in a log.|List what may and may not be copied into a submission.|Write the facts, duties, and options for one ethics case.|Name one conflict of interest in a student project team.|What should an ethical analysis include?|When is copying plagiarism?|What data should a system avoid collecting?|What is a conflict of interest?|Why does public safety matter in computing work?|Ethics|Privacy|Property|Law|Conflict|Analysis
PF|Programming Fundamentals|Programming Fundamentals is the base of later coding courses: values, control flow, functions, arrays, and programs that can be tested.|Types, variables, and input|Conditions and loops|Functions and parameters|Arrays and strings|Tracing a program by hand|Testing with chosen inputs|Trace a loop on paper before you trust the output. Most early bugs are off-by-one or a condition that never changes.|A function should do one job and return a result the caller can use.|Choose test inputs: a normal case, an empty case, and a boundary case.|Write the program in small pieces that compile.|Trace a loop with a table of variables.|Write a function and call it with three inputs.|Store values in an array and compute a total.|Record expected and actual output for each test.|What does a trace table record?|Why should a loop condition eventually change?|What should a function return?|Which test cases should you choose?|How do you know a program is finished?|Values|Branches|Loops|Functions|Arrays|Tests
PFL|Programming Fundamentals Lab|The programming lab is a finished small program: it compiles, handles the stated inputs, and includes a short test record.|Editor, compiler, and error messages|Writing and running the lab task|Input checks|Functions that split the task|Test cases and sample output|Submission of source and results|Read the compiler error from the first message. Later messages are often consequences.|Check input before you compute. A lab program should not crash on a blank line if the brief says so.|Keep a test record with expected output.|Submit the source file the lab names.|Create the lab file and compile a minimal program.|Implement the task in functions.|Add input checks and one failing case.|Fill the test record and submit the named files.|Does the program compile without errors?|Does invalid input get a message?|Do the tests match the brief?|Are the submitted files the ones named?|Can the output be reproduced?|Setup|Code|Check|Split|Test|Submit
QT1|Quran Translation I|Quran Translation I begins the translation sequence. Prepare the assigned passage, follow the lecture, and write the meaning in your own words.|Read the assigned passage before class|Note words explained in lecture|Write the meaning after class|Keep questions for the teacher|Revise named passages|Follow the class method|Read the passage before class.|After class, write the meaning in your own words and correct it from your notes.|Ask about words the lecture did not yet settle.|Revise only from the passages and notes of this course.|List the assigned passage and words to ask about.|Write a short meaning after class.|Correct it from the lecture notes.|Make a revision list.|Which passage is assigned?|Which words were explained?|Can you restate the meaning?|What is still unclear?|Which passages are named for revision?|Read|Words|Class|Meaning|Ask|Revise
QT3|Quran Translation III|Quran Translation III continues the sequence. Preparation, class notes, and own-words revision stay the core method.|Prepare the assigned passage|Track explanations given in class|Write a corrected meaning|Connect this week's passage with earlier notes where the teacher does|Revise the named list|Ask before adding outside commentary|Prepare longer passages in parts.|Write the teacher's explanation beside the verse reference used in class.|Correct your meaning the same day.|Keep outside material separate from assessed class notes.|Prepare the passage in parts.|Write the lecture explanation.|Correct your meaning.|Update the revision list.|Which verses are assigned?|What explanation did the lecture give?|Does your meaning match the notes?|What remains unclear?|What is on the revision list?|Prepare|Listen|Write|Connect|Ask|Revise
QT7|Quran Translation VII|Quran Translation VII is the later stage of the sequence. Use the same disciplined method: prepare, attend to the lecture, write, and revise the named passages.|Prepare the assigned passage carefully|Record the lecture's explanation|Write a precise own-words meaning|Note links the teacher draws to earlier study|Revise for the announced assessment|Take remaining questions to class|At this stage, precision matters. Write the meaning, then check each sentence against the class notes.|If the lecture draws a link to an earlier passage, record that link only as the teacher stated it.|Do not replace class revision with an outside summary.|Bring remaining questions to class before the quiz.|Prepare the assigned verses.|Record the lecture explanation.|Check your written meaning sentence by sentence.|Confirm the revision list with the class announcement.|Which verses are assigned?|What did the lecture emphasise?|Does each sentence of your meaning match the notes?|Which link did the teacher draw?|What is still open to ask?|Prepare|Record|Check|Link|Revise|Ask
SE|Software Engineering|Software Engineering covers how a team builds software: process, requirements, design, implementation, testing, and maintenance.|Process models and when each one fits|Requirements and planning|Design, implementation, and review|Testing levels and defect tracking|Maintenance and change|Team roles and delivery|A process is a way to reduce surprise. Choose it for the risk and the rate of change, not for the name.|Testing starts from the requirement. A test with no expected result cannot fail usefully.|Maintenance is normal. Record the change, the reason, and the test that shows the old behaviour still holds where it should.|A team needs a visible plan and a way to report a blocked task.|Compare a plan-driven step and an iterative step for a campus portal.|Write three test cases from one requirement.|Record one defect with steps to reproduce.|Name the maintenance task after a schema change.|What does a process model organise?|Why does a test need an expected result?|What is the difference between verification and a demo?|What should a defect report include?|Why is maintenance part of engineering?|Process|Requirements|Design|Test|Maintain|Team
SRE|Software Requirement Engineering|Software Requirement Engineering turns needs into statements a designer and a tester can use, and keeps those statements agreed and traceable.|Stakeholders and elicitation|Functional and non-functional requirements|User stories, use cases, and acceptance criteria|Validation, conflict, and priority|Traceability from need to test|Change control for requirements|A requirement should be checkable. "The system should be fast" needs a measure before it can be tested.|Separate what the user needs from a design idea that arrived too early.|Conflicting requirements should be recorded and decided, not silently dropped.|Trace each requirement to a test or an inspection.|List stakeholders for a class portal and one need from each.|Rewrite three vague statements so they can be tested.|Write acceptance criteria for joining a class.|Make a small trace from requirement to test.|What makes a requirement checkable?|What is the difference between functional and non-functional?|Why record a conflict?|What does traceability connect?|When should a requirement change be controlled?|Stakeholders|Elicit|Specify|Validate|Trace|Change
SNA|System and Network Administration|System and Network Administration covers running machines and networks: accounts, services, addressing, monitoring, and recovery.|Users, groups, and permissions|Processes, services, and logs|IP addressing, DNS, and basic routing|Firewalls and remote access|Backup, patching, and monitoring|An incident note: time, symptom, action, result|Give each person an account. Shared administrator passwords hide who changed the system.|Read the log before restarting a service. The restart may clear the evidence.|A firewall rule should state the service, the source, and the reason.|Practise recovery. A backup plan includes the restore step.|List accounts and permissions for a small lab server.|Read a log excerpt and state the symptom.|Write three firewall rules and the reason for each.|Draft an incident note for a failed service.|Why avoid shared admin passwords?|What should you read before a restart?|What does a firewall rule need to specify?|Why is DNS part of administration?|What belongs in an incident note?|Accounts|Services|Addressing|Firewall|Backup|Incident
TBW|Technical and Business Writing|Technical and Business Writing produces documents a reader can use: clear structure, accurate claims, and a tone that fits the audience.|Audience, purpose, and tone|Technical descriptions and instructions|Reports, proposals, and memos|Revision for clarity and correctness|Citation and honest use of sources|Visuals that support the text|Write for the reader who must act on the document. Put the purpose and the requested action where that reader will see them.|An instruction should be a sequence the reader can follow. Test it by doing the steps yourself.|Cite the source of a fact, figure, or sentence you did not produce.|Revise once for structure and once for sentence errors.|Write a short instruction for joining a class portal.|Draft a memo that states a problem and a requested decision.|Revise one paragraph for shorter sentences.|Add citations for two facts in a short report.|Who is the audience?|Where should the requested action appear?|How do you test an instruction?|When is a citation required?|What should a revision pass check?|Audience|Instructions|Reports|Revision|Citation|Visuals
TOA|Theory of Automata and Formal Languages|Theory of Automata and Formal Languages studies machines and grammars that recognise languages: finite automata, regular expressions, and the limits of those machines.|Alphabets, strings, and languages|Deterministic and nondeterministic finite automata|Regular expressions and equivalence|Grammars and the Chomsky hierarchy at an introductory level|Pumping arguments for non-regular languages|Limits: what a finite machine cannot remember|Define the alphabet and the language before drawing the machine.|A DFA has one transition for each state and symbol. An NFA may have several, or none.|If a language needs unbounded memory, a finite automaton is the wrong model. The pumping argument makes that precise for regular languages.|Trace an accepted string and a rejected string.|Draw a DFA for strings that end with a given suffix.|Convert a small NFA to a DFA.|Write a regular expression for a simple language.|Give one language that is not regular and say what memory it needs.|What is a language?|How does a DFA differ from an NFA?|What does equivalence mean for an expression and an automaton?|What does the pumping idea show?|Why can a finite machine not remember an unbounded count?|Languages|DFA|NFA|Regex|Grammar|Limits
'''


def load_table():
    for raw in TABLE.strip().splitlines():
        parts = raw.split("|")
        if len(parts) != 28:
            raise SystemExit(f"bad row {parts[0]} fields {len(parts)}")
        key, name, purpose = parts[0], parts[1], parts[2]
        topics = parts[3:9]
        notes = parts[9:13]
        practice = parts[13:17]
        revision = parts[17:22]
        weeks = parts[22:28]
        add(key, name, purpose, topics, notes, practice, revision, weeks)


def page(code, kind, title, course, body_html):
    return f"""<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>{html.escape(code)} {html.escape(title)}</title>
  <style>
    body {{ margin: 0; font-family: Georgia, "Times New Roman", serif; color: #1f1f1f; background: #f7f8fa; }}
    main {{ max-width: 760px; margin: 0 auto; padding: 32px 20px 64px; background: #fff; min-height: 100vh; }}
    .code {{ color: #1a73e8; font-family: Arial, sans-serif; letter-spacing: .04em; font-size: 13px; }}
    h1 {{ font-size: 32px; line-height: 1.2; margin: 8px 0 8px; }}
    h2 {{ font-size: 20px; margin-top: 28px; }}
    p, li {{ font-size: 17px; line-height: 1.55; }}
    .meta {{ color: #5f6368; font-family: Arial, sans-serif; font-size: 14px; }}
    a {{ color: #1a73e8; }}
    footer {{ margin-top: 36px; color: #5f6368; font-family: Arial, sans-serif; font-size: 13px; }}
  </style>
</head>
<body>
  <main>
    <div class="code">{html.escape(code)} · {html.escape(kind)}</div>
    <h1>{html.escape(title)}</h1>
    <p class="meta">{html.escape(course)}</p>
    {body_html}
    <footer>PUCITians study guide written for this portal. Use it with your class lectures. <a href="/Material/Download/{html.escape(code)}">Download {html.escape(code)}</a></footer>
  </main>
</body>
</html>
"""


def ul(items):
    return "<ul>" + "".join(f"<li>{html.escape(item)}</li>" for item in items) + "</ul>"


def paras(items):
    return "".join(f"<p>{html.escape(item)}</p>" for item in items)


def build_files(key, course):
    files = []
    specs = [
        ("01", "Guide", "Course map", f"<p>{html.escape(course['purpose'])}</p><h2>Study order</h2>{ul(course['weeks'])}<h2>What to cover</h2>{ul(course['topics'])}"),
        ("02", "Notes", "Core notes", paras(course["notes"])),
        ("03", "Practice", "Practice sheet", "<p>Do these without looking back, then check the notes.</p>" + ul(course["practice"])),
        ("04", "Revision", "Revision questions", "<p>Answer each question in a few sentences. If you cannot, return to the notes.</p>" + ul(course["revision"])),
    ]
    if key == "CLS":
        specs = [
            ("01", "Guide", "How classwork works", specs[0][3]),
            ("02", "Notes", "Using the class tabs", specs[1][3]),
            ("03", "Practice", "Try the classwork tab", specs[2][3]),
            ("04", "Revision", "Classwork check", specs[3][3]),
        ]
    for num, kind, title, body in specs:
        code = f"{key}-{num}"
        path = OUT / f"{code}.html"
        path.write_text(page(code, kind, title, course["name"], body), encoding="utf-8")
        files.append({"code": code, "title": title, "kind": kind})
    return files


def main():
    load_table()
    missing = sorted(set(TITLES.values()) - set(COURSES))
    extra = sorted(set(COURSES) - set(TITLES.values()) - {"CLS"})
    if missing or extra:
        raise SystemExit(f"missing {missing} extra {extra}")

    OUT.mkdir(parents=True, exist_ok=True)
    for old in OUT.glob("*.html"):
        old.unlink()

    catalog = {"shared": build_files("CLS", COURSES["CLS"]), "courses": {}}
    built = {"CLS"}
    for title, key in TITLES.items():
        if key not in built:
            catalog["courses"][key] = {
                "name": COURSES[key]["name"],
                "files": build_files(key, COURSES[key]),
            }
            built.add(key)
        else:
            catalog["courses"].setdefault(key, {"name": COURSES[key]["name"], "files": [
                {"code": f"{key}-0{n}", "title": t, "kind": k}
                for n, t, k in [(1, "Course map", "Guide"), (2, "Core notes", "Notes"), (3, "Practice sheet", "Practice"), (4, "Revision questions", "Revision")]
            ]})

    catalog["titles"] = TITLES
    CATALOG.write_text(json.dumps(catalog, indent=2), encoding="utf-8")
    print(f"wrote {len(list(OUT.glob('*.html')))} files")


if __name__ == "__main__":
    main()
