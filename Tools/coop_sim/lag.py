# A bad line between the two copies, on this PC only: 127.0.0.1:7778 -> 127.0.0.1:7777. python lag.py <delay ms> <jitter ms> <loss %>
import sys, socket, select, random, time, heapq
delay, jitter, loss = float(sys.argv[1]) / 1000, float(sys.argv[2]) / 1000, float(sys.argv[3]) / 100
front = socket.socket(socket.AF_INET, socket.SOCK_DGRAM); front.bind(('127.0.0.1', 7778))
back = socket.socket(socket.AF_INET, socket.SOCK_DGRAM); back.bind(('127.0.0.1', 0))
client, queue, n, sent, dropped = None, [], 0, 0, 0
while True:
    wait = max(0, queue[0][0] - time.perf_counter()) if queue else 0.5
    for s in select.select([front, back], [], [], min(wait, 0.001 if queue else 0.5))[0]:
        try: data, addr = s.recvfrom(65535)
        except ConnectionResetError: continue
        if s is front: client = addr; out, to = back, ('127.0.0.1', 7777)
        else: out, to = front, client
        if random.random() < loss: dropped += 1; continue
        n += 1; heapq.heappush(queue, (time.perf_counter() + delay + random.uniform(-jitter, jitter), n, out, data, to))
    while queue and queue[0][0] <= time.perf_counter():
        _, _, out, data, to = heapq.heappop(queue)
        if to: out.sendto(data, to); sent += 1
        if sent % 2000 == 1: print('sent', sent, 'dropped', dropped, flush=True)
