const loginScreen = document.getElementById('login-screen');
        const dashboardScreen = document.getElementById('dashboard-screen');
        const loginForm = document.getElementById('loginForm');
        const logoutBtn = document.getElementById('logoutBtn');
        const employeeListDiv = document.getElementById('employeeList');
        const resultsDiv = document.getElementById('results');
        const employeeDetailsDiv = document.getElementById('employeeDetails');
        const performanceReviewsDiv = document.getElementById('performanceReviews');
        const growthPotentialDataDiv = document.getElementById('growthPotentialData');
        const visualIndicatorsDiv = document.getElementById('visualIndicators');

        let jwtToken = localStorage.getItem('jwtToken');

        const checkLogin = () => {
            if (jwtToken) {
                showScreen(dashboardScreen);
                fetchAllEmployees(); // Fetch employees when dashboard is shown
            } else {
                showScreen(loginScreen);
            }
        };

        loginForm.addEventListener('submit', async (event) => {
            event.preventDefault();

            const email = event.target.email.value; // Access by name
            const password = event.target.password.value; // Access by name

            try {
                const response = await fetch('/api/Auth/Login', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                    },
                    body: JSON.stringify({ email, password }),
                });

                const data = await response.json();

                if (response.ok) {
                    // Login successful
                    console.log('Login successful:', data);
                    // Store the token (e.g., in localStorage)
                    localStorage.setItem('jwtToken', data.token);
                    alert('Login successful!');
                    checkLogin();
                    window.location.reload(); // Reload to fetch employees and show dashboard
                } else {
                    // Login failed
                    console.error('Login failed:', data.message);
                    alert(`Login failed: ${data.message || 'Invalid credentials'}`);
                }
            } catch (error) {
                console.error('Error during login:', error);
                alert('An error occurred during login. Please try again.');
            }
        });

        const frequencyMap = {
            "Never": 0,
            "Rarely": 1,
            "Frequently": 3,
            "Almost always": 4,
            "Always": 5,
            "Not observed": "not-observed"
        };

        const showScreen = (screen) => {
            loginScreen.classList.add('hidden');
            dashboardScreen.classList.add('hidden');
            screen.classList.remove('hidden');
        };

        const fetchAllEmployees = async () => {
            if (!jwtToken) return;

            try {
                const response = await fetch('/api/employee/all', {
                    headers: { 'Authorization': `Bearer ${jwtToken}` }
                });

                if(response.status === 401) {
                    alert('Session expired. Please log in again.');
                    localStorage.removeItem('jwtToken');
                    jwtToken = null;
                    checkLogin();
                    return;
                }

                if (response.ok) {
                    let employees = await response.json();
                    // Assuming /api/employee/all now returns a clean array/list of Employee objects
                    // If it still returns with $values, you might need a DTO for Employee as well.
                    // For now, we'll assume it's clean or handle $values if present.

                    employeeListDiv.innerHTML = ''; // Clear previous list
                    const employeeArray = employees.$values || employees; // Handle $values if present

                    if (employeeArray && employeeArray.length > 0) {
                        employeeArray.forEach(employee => {
                            const employeeItem = document.createElement('div');
                            employeeItem.className = 'employee-list-item';
                            employeeItem.textContent = employee.fullName;
                            employeeItem.dataset.employeeId = employee.id; // Store ID for later use
                            employeeItem.addEventListener('click', () => fetchEmployeeData(employee.id));
                            employeeListDiv.appendChild(employeeItem);
                        });
                    } else {
                        employeeListDiv.innerHTML = '<p>No employees found.</p>';
                    }
                } else {
                    const errorData = await response.json();
                    alert(`Error fetching employee list: ${errorData.message || response.statusText}`);
                }
            } catch (error) {
                console.error('Fetch all employees error:', error);
                alert('An error occurred while fetching the employee list.');
            }
        };

        const fetchEmployeeData = async (employeeId) => {
            if (!jwtToken) {
                alert('Please log in first.');
                checkLogin();
                return;
            }

            const headers = {
                'Authorization': `Bearer ${jwtToken}`
            };

            try {
                // Fetch performance history (now returns DTOs)
                const historyResponse = await fetch(`/api/Performance/employee/${employeeId}/history`, { headers });
                const currentScoreResponse = await fetch(`/api/Performance/employee/${employeeId}/current-score`, { headers });
                const growthPotentialResponse = await fetch(`/api/Performance/employee/${employeeId}/growth-potential`, { headers });
                const timeToNextRoleResponse = await fetch(`/api/Performance/employee/${employeeId}/time-to-next-role`, { headers });

                if (historyResponse.ok && currentScoreResponse.ok && growthPotentialResponse.ok && timeToNextRoleResponse.ok) {
                    const performanceHistory = await historyResponse.json();
                    const currentScoreData = await currentScoreResponse.json();
                    const growthPotentialData = await growthPotentialResponse.json();
                    const timeToNextRoleData = await timeToNextRoleResponse.json();

                    // Fetch employee details separately if needed, or pass them from fetchAllEmployees
                    // For now, we'll assume we can get basic employee details from the /api/employee/all list
                    // or fetch them if necessary (e.g., /api/employee/{employeeId})
                    const employeeDetailsResponse = await fetch(`/api/employee/${employeeId}`, { headers });
                    let employeeDetails = {};
                    if (employeeDetailsResponse.ok) {
                        employeeDetails = await employeeDetailsResponse.json();
                    } else {
                        console.warn(`Could not fetch full employee details for ID ${employeeId}. Displaying partial data.`);
                    }

                    // Display Employee Details (using fetched details or a placeholder)
                    employeeDetailsDiv.innerHTML = `
                        <h3>${employeeDetails.fullName || `Employee ID: ${employeeId}`}</h3>
                        <p><strong>Email:</strong> ${employeeDetails.email || 'N/A'}</p>
                        <p><strong>Job Level:</strong> ${employeeDetails.jobLevel || 'N/A'}</p>
                        <p><strong>Career Track:</strong> ${employeeDetails.careerTrack || 'N/A'}</p>
                        <p><strong>Company Tenure:</strong> ${employeeDetails.companyTenureMonths !== undefined ? employeeDetails.companyTenureMonths + ' months' : 'N/A'}</p>
                        <p><strong>Time in Current Role:</strong> ${employeeDetails.timeInCurrentRoleMonths !== undefined ? employeeDetails.timeInCurrentRoleMonths + ' months' : 'N/A'}</p>
                    `;

                    // Display Performance Reviews
                    performanceReviewsDiv.innerHTML = '<h3>Performance Reviews</h3>';
                    if (performanceHistory.$values && performanceHistory.$values.length > 0) {
                        performanceHistory.$values.forEach(review => {
                            const reviewDiv = document.createElement('div');
                            const reviewDate = new Date(review.reviewDate);
                            const formattedDate = reviewDate instanceof Date && !isNaN(reviewDate) ? reviewDate.toLocaleDateString() : 'Invalid Date';
                            reviewDiv.innerHTML += `<h4>Review Date: ${formattedDate}</h4>`;
                            if (review.reviewItems.$values && review.reviewItems.$values.length > 0) {
                                review.reviewItems.$values.forEach(item => {
                                    const categoryName = item.category || 'N/A';
                                    const freqName = item.frequency;
                                    const freqValue = frequencyMap[freqName];

                                    const itemDiv = document.createElement('div');
                                    itemDiv.className = 'review-item';
                                    itemDiv.innerHTML = `<strong>Category:</strong> ${categoryName}, <strong>Frequency:</strong> `;

                                    const indicator = document.createElement('span');
                                    indicator.className = `visual-indicator score-${freqValue}`;
                                    indicator.textContent = freqName;
                                    itemDiv.appendChild(indicator); // Append indicator next to the item

                                    reviewDiv.appendChild(itemDiv);
                                });
                            }
                            performanceReviewsDiv.appendChild(reviewDiv);
                        });
                    } else {
                        performanceReviewsDiv.innerHTML += '<p>No performance reviews available.</p>';
                    }

                    // Display Growth Potential and Current Score
                    growthPotentialDataDiv.innerHTML = `
                        <h3>Performance Summary</h3>
                        <p><strong>Current Average Score:</strong> ${currentScoreData.currentAverageScore !== undefined ? currentScoreData.currentAverageScore.toFixed(2) : 'N/A'}</p>
                        <p><strong>Growth Potential Score:</strong> ${growthPotentialData.growthPotential !== undefined ? growthPotentialData.growthPotential.toFixed(2) : 'N/A'}</p>
                        <p><strong>Estimated Time to Next Role:</strong> ${timeToNextRoleData.estimatedTimeToNextRoleMonths !== undefined ? timeToNextRoleData.estimatedTimeToNextRoleMonths.toFixed(0) + ' months' : 'N/A'}</p>
                    `;

                    

                    resultsDiv.classList.remove('hidden');
                } else {
                    const errorData = await (historyResponse.ok ? historyResponse.json() : historyResponse.json()); // Get error from first non-ok response
                    alert(`Error fetching data: ${errorData.message || 'One or more performance data fetches failed.'}`);
                }
            } catch (error) {
                console.error('Fetch error:', error);
                alert('An error occurred while fetching data.');
            }
        };

        logoutBtn.addEventListener('click', () => {
            localStorage.removeItem('jwtToken');
            jwtToken = null;
            checkLogin();
            resultsDiv.classList.add('hidden'); // Hide results on logout
        });

        // Initial check on page load
        checkLogin();
