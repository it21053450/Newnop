import { useState } from 'react';
import type { ProjectMember, Task } from '../types';
import { createTask } from '../api/tasks';
import {
  Dialog, DialogTitle, DialogContent, DialogActions,
  Button, TextField, MenuItem, Alert, CircularProgress, Box, Typography,
} from '@mui/material';
import AddTaskRoundedIcon from '@mui/icons-material/AddTaskRounded';

interface Props {
  projectId: string;
  members: ProjectMember[];
  onCreated: (task: Task) => void;
  onClose: () => void;
}

export default function CreateTaskModal({ projectId, members, onCreated, onClose }: Props) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [priority, setPriority] = useState(1);
  const [assigneeId, setAssigneeId] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const todayStr = new Date().toISOString().split('T')[0];

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!title.trim()) { setError('Title is required.'); return; }
    if (dueDate && dueDate < todayStr) { setError('Due date cannot be in the past.'); return; }
    setError('');
    setLoading(true);
    try {
      const { data } = await createTask(projectId, {
        title: title.trim(),
        description: description.trim() || undefined,
        priority,
        assigneeId: assigneeId || undefined,
        dueDate: dueDate ? new Date(dueDate).toISOString() : undefined,
      });
      onCreated(data.data!);
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message;
      setError(msg ?? 'Failed to create task.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <Dialog open onClose={onClose} maxWidth="sm" fullWidth
      PaperProps={{ sx: { borderRadius: 3, overflow: 'visible' } }}>
      {/* Gradient title bar */}
      <DialogTitle sx={{ p: 0 }}>
        <Box sx={{
          background: 'linear-gradient(135deg, #5b6ef5, #818cf8)',
          px: 3, py: 2.5, borderRadius: '12px 12px 0 0',
          display: 'flex', alignItems: 'center', gap: 1.5,
        }}>
          <Box sx={{ background: 'rgba(255,255,255,0.2)', borderRadius: 2, p: 0.8, display: 'flex' }}>
            <AddTaskRoundedIcon sx={{ color: '#fff', fontSize: 20 }} />
          </Box>
          <Typography sx={{ fontFamily: "'Plus Jakarta Sans', sans-serif", fontWeight: 800,
            fontSize: 18, color: '#fff' }}>
            New Task
          </Typography>
        </Box>
      </DialogTitle>

      <Box component="form" onSubmit={handleSubmit}>
        <DialogContent sx={{ pt: 3, pb: 1, px: 3, display: 'flex', flexDirection: 'column', gap: 2 }}>
          {error && <Alert severity="error" sx={{ borderRadius: 2 }}>{error}</Alert>}

          <TextField
            label="Title"
            required
            fullWidth
            autoFocus
            value={title}
            onChange={e => setTitle(e.target.value)}
            placeholder="What needs to be done?"
            inputProps={{ maxLength: 300 }}
            sx={{ '& .MuiOutlinedInput-root': { borderRadius: 2 } }}
          />

          <TextField
            label="Description"
            fullWidth
            multiline
            rows={3}
            value={description}
            onChange={e => setDescription(e.target.value)}
            placeholder="Optional details..."
            inputProps={{ maxLength: 2000 }}
            sx={{ '& .MuiOutlinedInput-root': { borderRadius: 2 } }}
          />

          <Box sx={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 2 }}>
            <TextField
              select
              label="Priority"
              fullWidth
              value={priority}
              onChange={e => setPriority(Number(e.target.value))}
              sx={{ '& .MuiOutlinedInput-root': { borderRadius: 2 } }}
            >
              <MenuItem value={0}>Low</MenuItem>
              <MenuItem value={1}>Medium</MenuItem>
              <MenuItem value={2}>High</MenuItem>
              <MenuItem value={3}>Critical</MenuItem>
            </TextField>

            <TextField
              label="Due Date"
              type="date"
              fullWidth
              value={dueDate}
              onChange={e => setDueDate(e.target.value)}
              inputProps={{ min: todayStr }}
              InputLabelProps={{ shrink: true }}
              sx={{ '& .MuiOutlinedInput-root': { borderRadius: 2 } }}
            />
          </Box>

          <TextField
            select
            label="Assign To"
            fullWidth
            value={assigneeId}
            onChange={e => setAssigneeId(e.target.value)}
            sx={{ '& .MuiOutlinedInput-root': { borderRadius: 2 } }}
          >
            <MenuItem value=""><em>Unassigned</em></MenuItem>
            {members.map(m => (
              <MenuItem key={m.userId} value={m.userId}>{m.name}</MenuItem>
            ))}
          </TextField>
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 3, pt: 1, gap: 1 }}>
          <Button onClick={onClose} variant="outlined"
            sx={{ borderRadius: 2, borderColor: '#e2e8f0', color: '#64748b',
              '&:hover': { borderColor: '#cbd5e1', background: '#f8fafc' } }}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={loading}
            sx={{ borderRadius: 2, fontWeight: 700, minWidth: 130,
              background: 'linear-gradient(135deg, #5b6ef5, #818cf8)',
              '&:hover': { background: 'linear-gradient(135deg, #4f63e8, #7280f5)' } }}>
            {loading ? <CircularProgress size={18} sx={{ color: '#fff' }} /> : 'Create Task'}
          </Button>
        </DialogActions>
      </Box>
    </Dialog>
  );
}
