// 状态界面 JavaScript

// 车辆状态数据
const vehicleStatus = {
    'T1': { connected: false, cycleMode: 'auto' },
    'L1': { connected: false, cycleMode: 'auto' },
    'X1': { connected: false, cycleMode: 'auto' },
    'M1': { connected: false, cycleMode: 'auto' }
};

// 初始化
document.addEventListener('DOMContentLoaded', function() {
    // 更新时间
    updateTime();
    setInterval(updateTime, 1000);
    
    // 初始化 SignalR
    initStatusSignalR();
    
    // 定时刷新状态
    setInterval(refreshStatus, 1000);
});

// 更新时间
function updateTime() {
    const now = new Date();
    const timeEl = document.getElementById('currentTime');
    if (timeEl) {
        timeEl.textContent = now.toLocaleTimeString('zh-CN');
    }
}

// 初始化 SignalR
function initStatusSignalR() {
    // 复用主界面的连接
    if (typeof connection !== 'undefined' && connection.state === 'Connected') {
        setupStatusHandlers();
    } else {
        // 创建新连接
        if (typeof signalR !== 'undefined') {
            connection = new signalR.HubConnectionBuilder()
                .withUrl("/interlockHub")
                .withAutomaticReconnect()
                .build();
            
            setupStatusHandlers();
            
            connection.start().catch(err => {
                console.error('SignalR 连接失败:', err);
                // 使用模拟数据
                startSimulation();
            });
        } else {
            // SignalR 未加载，使用模拟数据
            startSimulation();
        }
    }
}

// 设置状态处理器
function setupStatusHandlers() {
    connection.on("VehicleStatusUpdate", function(status) {
        updateVehicleStatusUI(status);
    });
    
    connection.on("PositionUpdate", function(position) {
        updatePositionUI(position);
    });
}

// 更新车辆状态 UI
function updateVehicleStatusUI(status) {
    const code = status.VehicleCode?.toUpperCase() || '';
    const prefix = getVehiclePrefix(code);
    if (!prefix) return;
    
    // 更新连接状态
    const connectionEl = document.getElementById(`${prefix}Connection`);
    if (connectionEl) {
        const dot = connectionEl.querySelector('.status-dot');
        const text = connectionEl.querySelector('.status-text');
        
        if (status.Connected) {
            dot.classList.remove('offline');
            text.textContent = '在线';
        } else {
            dot.classList.add('offline');
            text.textContent = '离线';
        }
    }
    
    // 更新基本信息
    updateElement(`${prefix}Position`, status.Position);
    updateElement(`${prefix}CarNo`, status.CarNumber);
    updateElement(`${prefix}Current`, status.Current);
    updateElement(`${prefix}CodeNo`, status.CodeNumber);
    updateElement(`${prefix}CableAddr`, status.CableAddress);
    
    // 更新运行状态
    updateStatusIndicator(`${prefix}StatusAuto`, status.IsAutoMode);
    updateStatusIndicator(`${prefix}StatusManual`, status.IsManualMode);
    updateStatusIndicator(`${prefix}StatusRun`, status.IsRunning);
    updateStatusIndicator(`${prefix}StatusTravel`, status.IsTraveling);
    
    // 更新变频器信息
    updateElement(`${prefix}Inv1Status`, status.Inverter1Status);
    updateElement(`${prefix}InvVoltage`, status.InverterVoltage);
    updateElement(`${prefix}InvCurrent`, status.InverterCurrent);
    updateElement(`${prefix}Inv1Fault`, status.Inverter1Fault);
    
    // 如果有故障代码，高亮显示
    if (status.Inverter1Fault && status.Inverter1Fault !== '0' && status.Inverter1Fault !== '0000') {
        const faultEl = document.getElementById(`${prefix}Inv1Fault`);
        if (faultEl) {
            faultEl.parentElement.classList.add('error');
        }
    }
}

// 更新位置 UI
function updatePositionUI(position) {
    const code = position.VehicleCode?.toUpperCase() || '';
    const prefix = getVehiclePrefix(code);
    if (!prefix) return;
    
    updateElement(`${prefix}Position`, position.Address);
    
    // 熄焦车有车头车尾
    if (code === 'X1') {
        updateElement('quenchingHeadPos', position.HeadPosition);
        updateElement('quenchingTailPos', position.TailPosition);
    }
}

// 更新元素内容
function updateElement(id, value) {
    const el = document.getElementById(id);
    if (el && value !== undefined) {
        el.textContent = value;
    }
}

// 更新状态指示灯
function updateStatusIndicator(id, isOn) {
    const item = document.getElementById(id);
    if (!item) return;
    
    const indicator = item.querySelector('.status-indicator');
    if (indicator) {
        indicator.classList.remove('on', 'off', 'warning', 'error');
        indicator.classList.add(isOn ? 'on' : 'off');
    }
    
    item.classList.toggle('active', isOn);
}

// 获取车辆前缀
function getVehiclePrefix(code) {
    const map = {
        'T1': 'pusher',
        'W1': 'pusher',
        'L1': 'guide',
        'X1': 'quenching',
        'M1': 'coal'
    };
    return map[code?.toUpperCase()];
}

// 切换循环模式
function toggleCycle(vehicleCode) {
    const status = vehicleStatus[vehicleCode];
    if (!status) return;
    
    status.cycleMode = status.cycleMode === 'auto' ? 'manual' : 'auto';
    
    // 更新 UI
    const prefix = getVehiclePrefix(vehicleCode);
    const modeEl = document.getElementById(`${prefix}CycleMode`);
    if (modeEl) {
        modeEl.textContent = status.cycleMode === 'auto' ? '自动' : '手动';
    }
    
    // 通知后端
    if (typeof connection !== 'undefined' && connection.state === 'Connected') {
        connection.invoke('SetCycleMode', vehicleCode, status.cycleMode);
    }
}

// 刷新状态
function refreshStatus() {
    if (typeof connection === 'undefined' || connection.state !== 'Connected') {
        // 使用模拟数据
        updateSimulationData();
    }
}

// 开始模拟
function startSimulation() {
    console.log('使用模拟数据');
    setInterval(updateSimulationData, 1000);
}

// 更新模拟数据
function updateSimulationData() {
    const vehicles = ['T1', 'L1', 'X1', 'M1'];
    
    vehicles.forEach(code => {
        const prefix = getVehiclePrefix(code);
        if (!prefix) return;
        
        // 模拟位置变化
        const posEl = document.getElementById(`${prefix}Position`);
        if (posEl) {
            const currentPos = parseInt(posEl.textContent) || 50000;
            const newPos = currentPos + (Math.random() - 0.5) * 100;
            posEl.textContent = Math.round(Math.max(0, Math.min(100000, newPos)));
        }
        
        // 随机状态变化
        const autoStatus = document.getElementById(`${prefix}StatusAuto`);
        if (autoStatus) {
            const indicator = autoStatus.querySelector('.status-indicator');
            if (indicator && Math.random() > 0.95) {
                indicator.classList.toggle('on');
                indicator.classList.toggle('off');
            }
        }
        
        // 变频器数据
        const voltageEl = document.getElementById(`${prefix}InvVoltage`);
        if (voltageEl) {
            voltageEl.textContent = Math.round(3800 + Math.random() * 100);
        }
        
        const currentEl = document.getElementById(`${prefix}InvCurrent`);
        if (currentEl) {
            currentEl.textContent = Math.round(50 + Math.random() * 20);
        }
    });
}
