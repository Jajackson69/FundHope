from flask import Flask
from flask import render_template
from flask import request 
from flask import redirect
from flask import url_for 



app = Flask(__name__)

users = {}

@app.route('/')
def home():
    return render_template('Mario and Luigi home page.html')

@app.route('/signup', methods=['GET', 'POST'])
def signup(): 
    if request.method == 'POST':
        first_name = request.form
        last_name = request.form
        email = request.form 
        password = request.form
        confirm_password = request.form
        if email in users: 
            return 'Email already used!'
        users[email] = password
        return redirect(url_for('login'))
    return render_template('Sign up code.html')

@app.route('login', methods=['GET', 'POST'])
def login():
    if request.method == 'POST':
        email = request.form['email']
        password = request.form['password']
        if email in users and users[email] == password:
            return 'Logged in succesfully!'
        else: 
            return 'Invalid email or password. Please try again.'
    return render_template('Login code.html')
if __name__ == '__main__':
    app.run()

