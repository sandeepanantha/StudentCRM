import os
import requests
import time

# Configuration
BASE_URL = os.getenv('BACKEND_URL', 'http://localhost:8090')

def simulate_phase_1():
    """Phase 1: Normal login with admin/admin password"""
    url = f'{BASE_URL}/api/auth/login'
    data = {'username': 'admin', 'password': 'Admin123!'}
    try:
        response = requests.post(url, json=data, timeout=10)
        if response.status_code == 200:
            print("✅ Phase 1: Normal login successful (status 200)")
            return True
        else:
            print(f"❌ Phase 1: Login failed with status {response.status_code}")
            return False
    except Exception as e:
        print(f"❌ Phase 1: Error during login: {e}")
        return False

def simulate_phase_2():
    """Phase 2: Brute force - 6 failed attempts from 203.0.113.99 with curl/attack User-Agent"""
    url = f'{BASE_URL}/api/auth/login'
    ip = '203.0.113.99'
    user_agent = 'curl/attack'
    failed_attempts = 0
    for i in range(6):
        data = {'username': 'admin', 'password': 'wrong_password'}
        try:
            response = requests.post(url, json=data, headers={"X-Forwarded-For": ip, "User-Agent": user_agent}, timeout=10)
            if response.status_code == 401:
                print(f"⚠️ Phase 2: Failed login attempt {i+1} from {ip} (status 401)")
                failed_attempts += 1
            else:
                print(f"❌ Phase 2: Unexpected status {response.status_code} on attempt {i+1}")
        except Exception as e:
            print(f"❌ Phase 2: Error during login attempt {i+1}: {e}")
    print(f"✅ Phase 2: Brute force completed. {failed_attempts} failed attempts detected.")
    return True

def simulate_phase_3():
    """Phase 3: Credential stuffing - 5 attempts with unknown usernames"""
    url = f'{BASE_URL}/api/auth/login'
    failed_attempts = 0
    usernames = ['user1', 'user2', 'user3', 'user4', 'user5']
    for username in usernames:
        data = {'username': username, 'password': 'Admin123!'}
        try:
            response = requests.post(url, json=data, timeout=10)
            if response.status_code == 401:
                print(f"⚠️ Phase 3: Failed login attempt with username {username} (status 401)")
                failed_attempts += 1
            else:
                print(f"❌ Phase 3: Unexpected status {response.status_code} on attempt with {username}")
        except Exception as e:
            print(f"❌ Phase 3: Error during login attempt with {username}: {e}")
    print(f"✅ Phase 3: Credential stuffing completed. {failed_attempts} failed attempts detected.")
    return True

if __name__ == '__main__':
    print("🚀 Starting anomaly simulation...")
    
    # Phase 1
    phase1_success = simulate_phase_1()
    
    # Phase 2
    simulate_phase_2()
    
    # Phase 3
    simulate_phase_3()
    
    # Summary
    if phase1_success:
        print("✅ PASS: All phases completed successfully.")
    else:
        print("❌ FAIL: Phase 1 failed. Check backend logs for detailed errors.")