// 全局变量
let connection;
let currentArea = 0;
let pendingAction = null;
let cycleMode = 'auto';
const alarms = [];
const MAX_ALARMS = 50;

// 车辆数据
const vehicles = {
    'W1': { name: '推焦车', code: 'W1', position: 0, target: 0, speed: 0, current: 0, status: 'offline' },
    'L1': { name: '拦焦车', code: 'L1', position: 0, target: 0, speed: 0, current: 0, status: 'offline' },
    'X1': { name: '熄焦车', code: 'X1', position: 0, target: 0, speed: 0, current: 0, status: 'offline' },
    'M1': { name: '装煤车', code: 'M1', position: 0, target: 0, speed: 0, current: 0, status: 'offline' }
};

// 初始化
document.addEventListener('DOMContentLoaded', function() {
    // 初始化时间显示
    updateTime();
    setInterval(updateTime, 1000);
    
    // 设置登录时间
    document.getElementById('loginTime').textContent = new Date().toLocaleString('zh-CN');

    // 初始化焦炉孔
    initOvenHoles(55);

    // 初始化 SignalR 连接
    initSignalR();

    // 模式切换
    document.querySelectorAll('.mode-item').forEach(item => {
        item.addEventListener('click', function() {
            const mode = this.dataset.mode;
            setMode(mode);
        });
    });

    // 车辆选择
    document.querySelectorAll('.vehicle-item').forEach(item => {
        item.addEventListener('click', function() {
            document.querySelectorAll('.vehicle-item').forEach(v => v.classList.remove('active'));
            this.classList.add('active');
            const vehicle = this.dataset.vehicle;
            highlightVehicleCard(vehicle);
        });
    });
});

// 更新时间显示
function updateTime() {
    const now = new Date();
    document.getElementById('currentDate').textContent = 
        now.toLocaleDateString('zh-CN', { year: 'numeric', month: '2-digit', day: '2-digit' });
    document.getElementById('currentTime').textContent = 
        now.toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' });
}

// 初始化焦炉孔
function initOvenHoles(count) {
    const container = document.getElementById('ovenHoles');
    container.innerHTML = '';
    
    for (let i = 1; i <= count; i++) {
        const hole = document.createElement('div');
        hole.className = 'oven-hole';
        hole.id = `oven-${i}`;
        hole.textContent = i;
        hole.title = `#${i} 炉号`;
        container.appendChild(hole);
    }
}

// 设置模式
function setMode(mode) {
    cycleMode = mode;
    
    // 更新状态显示
    document.getElementById('modeAuto').textContent = mode === 'auto' ? '●' : '○';
    document.getElementById('modeManual').textContent = mode === 'manual' ? '●' : '○';
    document.getElementById('modeSimulation').textContent = mode === 'simulation' ? '●' : '○';
    
    // 更新循环状态显示
    document.getElementById('cycleStatus').textContent = 
        mode === 'auto' ? '自动' : mode === 'manual' ? '手动' : '仿真';
    
    // 更新模式项样式
    document.querySelectorAll('.mode-item').forEach(item => {
        item.classList.toggle('active', item.dataset.mode === mode);
    });
    
    // 通知后端
    if (connection && connection.state === 'Connected') {
        connection.invoke('SetMode', mode);
    }
}

// 高亮车辆卡片
function highlightVehicleCard(vehicle) {
    const cardMap = {
        'pusher': 'pusherDetail',
        'guide': 'guideDetail',
        'quenching': 'quenchingDetail',
        'coal': 'coalDetail'
    };
    
    document.querySelectorAll('.detail-card').forEach(card => {
        card.style.borderColor = '';
    });
    
    const cardId = cardMap[vehicle];
    if (cardId) {
        const card = document.getElementById(cardId);
        if (card) {
            card.style.borderColor = '#00d4ff';
        }
    }
}

// 初始化 SignalR 连接
function initSignalR() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/interlockHub")
        .configureLogging(signalR.LogLevel.Information)
        .withAutomaticReconnect([0, 1000, 3000, 5000, 10000])
        .build();

    // 连接状态变化
    connection.onreconnecting(error => {
        console.log(`正在重新连接: ${error}`);
        updateConnectionStatus(false);
    });

    connection.onreconnected(connectionId => {
        console.log(`重新连接成功`);
        subscribeToArea(currentArea);
        updateConnectionStatus(true);
    });

    connection.onclose(error => {
        console.log(`连接已关闭: ${error}`);
        updateConnectionStatus(false);
        setTimeout(startConnection, 5000);
    });

    // 接收位置更新
    connection.on("PositionUpdate", function(position) {
        updateVehiclePosition(position);
    });

    // 接收联锁状态更新
    connection.on("InterlockUpdate", function(status) {
        updateInterlockStatus(status);
    });

    // 接收报警
    connection.on("Alarm", function(alarm) {
        addAlarm(alarm);
    });

    // 接收系统消息
    connection.on("SystemMessage", function(message) {
        showToast(message.Message, message.Type);
    });

    // 启动连接
    startConnection();
}

// 启动 SignalR 连接
async function startConnection() {
    try {
        await connection.start();
        console.log("SignalR 连接成功");
        updateConnectionStatus(true);
        subscribeToArea(currentArea);
    } catch (err) {
        console.error("SignalR 连接失败:", err);
        updateConnectionStatus(false);
        setTimeout(startConnection, 5000);
    }
}

// 订阅炉区数据
async function subscribeToArea(areaNumber) {
    try {
        await connection.invoke("SubscribeArea", areaNumber);
        console.log(`已订阅炉区 ${areaNumber}`);
    } catch (err) {
        console.error(`订阅炉区失败:`, err);
    }
}

// 更新连接状态
function updateConnectionStatus(connected) {
    // 可以更新界面上的连接状态指示器
    console.log('连接状态:', connected ? '已连接' : '未连接');
}

// 更新车辆位置
function updateVehiclePosition(position) {
    const code = position.VehicleCode?.toUpperCase() || '';
    
    // 更新车辆数据
    if (vehicles[code]) {
        vehicles[code].position = position.Address || 0;
        vehicles[code].speed = position.Speed || 0;
        vehicles[code].status = position.LostConnection ? 'offline' : 'online';
    }
    
    // 更新动画中的车辆位置
    updateVehicleSprite(code, position);
    
    // 更新详情卡片
    updateVehicleDetail(code, position);
}

// 更新车辆动画精灵
function updateVehicleSprite(code, position) {
    const spriteMap = {
        'W1': 'pusherSprite',
        'T1': 'pusherSprite',
        'L1': 'guideSprite',
        'X1': 'quenchingSprite',
        'M1': 'coalSprite'
    };
    
    const spriteId = spriteMap[code];
    if (!spriteId) return;
    
    const sprite = document.getElementById(spriteId);
    if (!sprite) return;
    
    // 计算位置百分比 (假设轨道范围 0-100000mm)
    const maxPosition = 100000;
    const percent = Math.min(90, Math.max(5, (position.Address / maxPosition) * 100));
    sprite.style.left = `${percent}%`;
    
    // 更新位置信息
    const currentSpan = sprite.querySelector('.pos-current');
    if (currentSpan) {
        currentSpan.textContent = `${(position.Address / 1000).toFixed(1)}m`;
    }
}

// 更新车辆详情卡片
function updateVehicleDetail(code, position) {
    const detailMap = {
        'W1': 'pusher',
        'T1': 'pusher',
        'L1': 'guide',
        'X1': 'quenching',
        'M1': 'coal'
    };
    
    const prefix = detailMap[code];
    if (!prefix) return;
    
    // 当前位置
    const currentEl = document.getElementById(`${prefix}Current`);
    if (currentEl) currentEl.textContent = `${(position.Address / 1000).toFixed(1)} m`;
    
    // 目标位置
    const targetEl = document.getElementById(`${prefix}Target`);
    if (targetEl) targetEl.textContent = `${(position.TargetAddress / 1000).toFixed(1)} m`;
    
    // 速度
    const speedEl = document.getElementById(`${prefix}Speed`);
    if (speedEl) speedEl.textContent = `${(position.Speed / 1000).toFixed(1)} m/s`;
    
    // 状态
    const statusEl = document.getElementById(`${prefix}Status`);
    if (statusEl) {
        if (position.LostConnection) {
            statusEl.textContent = '离线';
            statusEl.className = 'detail-value status-badge offline';
        } else if (position.IsAutoMode) {
            statusEl.textContent = '自动';
            statusEl.className = 'detail-value status-badge online';
        } else if (position.IsManualMode) {
            statusEl.textContent = '手动';
            statusEl.className = 'detail-value status-badge warning';
        } else {
            statusEl.textContent = '停止';
            statusEl.className = 'detail-value status-badge';
        }
    }
}

// 更新联锁状态
function updateInterlockStatus(status) {
    // 更新当前炉号
    document.getElementById('currentOven').textContent = 
        status.OvenNumber ? `${status.OvenNumber.toString().padStart(3, '0')} 炉` : '--- 炉';

    // 高亮当前炉号
    document.querySelectorAll('.oven-hole').forEach(h => h.classList.remove('active'));
    if (status.OvenNumber > 0) {
        const ovenHole = document.getElementById(`oven-${status.OvenNumber}`);
        if (ovenHole) ovenHole.classList.add('active');
    }

    // 更新联锁指示灯
    updateInterlockLight('interlock1', status.FirstLevelAllowPush);
    updateInterlockLight('interlock2', status.SecondLevelAllowPush);
    updateInterlockLight('interlock3', status.PushingInterlock);
    updateInterlockLight('interlock4', status.DoorOpenAllow);
    updateInterlockLight('interlock5', status.TravelInterlock);
}

// 更新联锁指示灯
function updateInterlockLight(id, isOn) {
    const el = document.getElementById(id);
    if (!el) return;
    
    const light = el.querySelector('.indicator-light');
    if (light) {
        light.classList.toggle('on', isOn);
        light.classList.toggle('off', !isOn);
    }
}

// 添加报警
function addAlarm(alarm) {
    // 添加到报警列表
    alarms.unshift(alarm);
    if (alarms.length > MAX_ALARMS) {
        alarms.pop();
    }
    
    // 更新报警计数
    document.getElementById('alarmCount').textContent = alarms.length;
    document.getElementById('alarmCountBadge').textContent = alarms.length;
    
    // 更新报警显示
    updateAlarmDisplay();
}

// 更新报警显示
function updateAlarmDisplay() {
    const container = document.getElementById('alarmList');
    
    if (alarms.length === 0) {
        container.innerHTML = '<span class="no-alarm">暂无报警</span>';
        return;
    }
    
    // 显示最新的几条报警
    const recentAlarms = alarms.slice(0, 5);
    container.innerHTML = recentAlarms.map(alarm => {
        const levelClass = alarm.AlarmLevel === 'critical' ? 'critical' : 
                          alarm.AlarmLevel === 'error' ? 'error' : 'warning';
        return `<span class="alarm-text ${levelClass}">[${alarm.VehicleCode}] ${alarm.Message}</span>`;
    }).join(' | ');
}

// 一键循环
function toggleCycle() {
    const btn = document.getElementById('cycleBtn');
    const status = document.getElementById('cycleStatus');
    
    if (cycleMode === 'auto') {
        setMode('manual');
        btn.textContent = '一键循环';
        status.textContent = '手动';
    } else {
        setMode('auto');
        btn.textContent = '一键循环';
        status.textContent = '自动';
    }
    
    // 通知后端启动循环
    if (connection && connection.state === 'Connected') {
        connection.invoke('ToggleCycle', cycleMode);
    }
}

// 发送车辆命令
function sendCommand(vehicleCode, command) {
    const commandMap = {
        'forward': { type: 1, name: '前进' },
        'backward': { type: 2, name: '后退' },
        'stop': { type: 3, name: '停止' }
    };

    const cmd = commandMap[command];
    if (!cmd) return;

    showToast(`正在向 ${vehicleCode} 发送${cmd.name}命令...`, 'info');

    fetch(`/api/interlockapi/vehicles/${vehicleCode}/command`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ CommandType: cmd.type, Execute: true })
    })
    .then(response => {
        if (response.ok) {
            showToast(`已向 ${vehicleCode} 发送${cmd.name}命令`, 'success');
        } else {
            showToast(`命令发送失败`, 'error');
        }
    })
    .catch(err => {
        showToast(`命令发送失败: ${err.message}`, 'error');
    });
}

// 触发紧急停止
function triggerEmergencyStop() {
    if (confirm('⚠️ 确定要触发紧急停止吗？所有车辆将立即停止运行！')) {
        fetch('/api/interlockapi/emergencystop', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' }
        })
        .then(response => {
            if (response.ok) {
                showToast('紧急停止已触发', 'error');
            } else {
                showToast('紧急停止触发失败', 'error');
            }
        })
        .catch(err => {
            showToast(`紧急停止触发失败: ${err.message}`, 'error');
        });
    }
}

// 显示调度对话框
function showDispatchModal() {
    document.getElementById('dispatchModal').style.display = 'flex';
}

// 关闭调度对话框
function closeDispatchModal() {
    document.getElementById('dispatchModal').style.display = 'none';
}

// 确认调度
function confirmDispatch() {
    const select = document.getElementById('dispatchSelect');
    const value = select.value;
    
    // 执行调度逻辑
    console.log('调度熄焦车:', value);
    closeDispatchModal();
    showToast(`熄焦车已调度至 ${value}#车`, 'success');
}

// 显示提示消息
function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.style.cssText = `
        position: fixed;
        top: 80px;
        right: 20px;
        padding: 12px 20px;
        border-radius: 6px;
        color: white;
        font-size: 14px;
        z-index: 9999;
        animation: slideInRight 0.3s ease;
        max-width: 300px;
        background: ${type === 'success' ? '#00ff88' : type === 'error' ? '#ff3366' : type === 'warning' ? '#ffcc00' : '#00d4ff'};
        color: ${type === 'warning' ? '#000' : type === 'success' ? '#000' : '#fff'};
    `;

    toast.textContent = message;
    document.body.appendChild(toast);

    setTimeout(() => {
        toast.style.animation = 'fadeOut 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// 添加动画样式
const style = document.createElement('style');
style.textContent = `
    @keyframes slideInRight {
        from { opacity: 0; transform: translateX(100%); }
        to { opacity: 1; transform: translateX(0); }
    }
    @keyframes fadeOut {
        from { opacity: 1; }
        to { opacity: 0; }
    }
`;
document.head.appendChild(style);
