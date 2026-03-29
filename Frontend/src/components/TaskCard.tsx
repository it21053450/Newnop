import type { Task } from '../types';
import { Box, Typography, Chip, Button, IconButton, Tooltip } from '@mui/material';
import EditRoundedIcon from '@mui/icons-material/EditRounded';
import DeleteOutlineRoundedIcon from '@mui/icons-material/DeleteOutlineRounded';
import Inventory2OutlinedIcon from '@mui/icons-material/Inventory2Outlined';
import ArrowForwardRoundedIcon from '@mui/icons-material/ArrowForwardRounded';
import PersonOutlineRoundedIcon from '@mui/icons-material/PersonOutlineRounded';
import CalendarTodayRoundedIcon from '@mui/icons-material/CalendarTodayRounded';
import { motion } from 'framer-motion';

const STATUS_LABELS: Record<number, string>  = { 0: 'To Do', 1: 'In Progress', 2: 'Done', 3: 'Cancelled' };
const STATUS_COLORS: Record<number, { bg: string; color: string }> = {
  0: { bg: '#eef2ff', color: '#5b6ef5' },
  1: { bg: '#fffbeb', color: '#d97706' },
  2: { bg: '#f0fdf4', color: '#16a34a' },
  3: { bg: '#fff1f2', color: '#dc2626' },
};
const PRIORITY_LABELS: Record<number, string> = { 0: 'Low', 1: 'Medium', 2: 'High', 3: 'Critical' };
const PRIORITY_COLORS: Record<number, string> = { 0: '#94a3b8', 1: '#3b82f6', 2: '#f97316', 3: '#dc2626' };
const PRIORITY_BG: Record<number, string>     = { 0: '#f8fafc', 1: '#eff6ff', 2: '#fff7ed', 3: '#fff1f2' };

const NEXT_STATUSES: Record<number, { label: string; value: number }[]> = {
  0: [{ label: 'Start', value: 1 }, { label: 'Cancel', value: 3 }],
  1: [{ label: 'Back', value: 0 }, { label: 'Done', value: 2 }, { label: 'Cancel', value: 3 }],
  2: [{ label: 'Cancel', value: 3 }],
  3: [],
};

interface Props {
  task: Task;
  onStatusChange: (taskId: string, status: number) => void;
  onArchive: (taskId: string) => void;
  onDelete: (taskId: string) => void;
  onEdit: (task: Task) => void;
}

export default function TaskCard({ task, onStatusChange, onArchive, onDelete, onEdit }: Props) {
  const canArchive   = (task.status === 2 || task.status === 3) && !task.isArchived;
  const nextStatuses = NEXT_STATUSES[task.status] ?? [];
  const statusStyle  = STATUS_COLORS[task.status];
  const isOverdue    = task.dueDate && new Date(task.dueDate) < new Date() && !task.isArchived;

  return (
    <motion.div
      layout
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0, scale: 0.96 }}
      whileHover={{ y: -2, transition: { duration: 0.15 } }}
      transition={{ duration: 0.25 }}
    >
      <Box sx={{
        background: '#fff',
        borderRadius: 3,
        p: 2,
        boxShadow: '0 2px 12px rgba(15,23,42,0.07)',
        border: '1px solid',
        borderColor: isOverdue ? '#fecaca' : 'rgba(15,23,42,0.06)',
        opacity: task.isArchived ? 0.7 : 1,
        display: 'flex', flexDirection: 'column', gap: 1.5,
        transition: 'box-shadow 0.2s, border-color 0.2s',
        '&:hover': { boxShadow: '0 6px 24px rgba(15,23,42,0.12)' },
      }}>

        {/* Top: status + priority badges */}
        <Box sx={{ display: 'flex', gap: 0.8, flexWrap: 'wrap', alignItems: 'center' }}>
          <Chip
            label={STATUS_LABELS[task.status]}
            size="small"
            sx={{ background: statusStyle.bg, color: statusStyle.color,
              fontWeight: 700, fontSize: 11, height: 22, borderRadius: 1.5 }}
          />
          <Chip
            label={`▲ ${PRIORITY_LABELS[task.priority]}`}
            size="small"
            sx={{ background: PRIORITY_BG[task.priority], color: PRIORITY_COLORS[task.priority],
              fontWeight: 700, fontSize: 11, height: 22, borderRadius: 1.5 }}
          />
          {task.isArchived && (
            <Chip label="Archived" size="small"
              sx={{ background: '#fef3c7', color: '#92400e', fontWeight: 600, fontSize: 11, height: 22, borderRadius: 1.5 }} />
          )}
        </Box>

        {/* Title + description */}
        <Box>
          <Typography sx={{ fontWeight: 700, fontSize: 14, color: '#0f172a', lineHeight: 1.4 }}>
            {task.title}
          </Typography>
          {task.description && (
            <Typography variant="caption" sx={{ color: '#64748b', display: 'block', mt: 0.4, lineHeight: 1.5 }}>
              {task.description}
            </Typography>
          )}
        </Box>

        {/* Meta row */}
        <Box sx={{ display: 'flex', gap: 1.5, flexWrap: 'wrap' }}>
          {task.assigneeName && (
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.4 }}>
              <PersonOutlineRoundedIcon sx={{ fontSize: 13, color: '#94a3b8' }} />
              <Typography variant="caption" sx={{ color: '#64748b', fontWeight: 500 }}>{task.assigneeName}</Typography>
            </Box>
          )}
          {task.dueDate && (
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.4 }}>
              <CalendarTodayRoundedIcon sx={{ fontSize: 12, color: isOverdue ? '#ef4444' : '#94a3b8' }} />
              <Typography variant="caption" sx={{ color: isOverdue ? '#ef4444' : '#64748b', fontWeight: isOverdue ? 700 : 500 }}>
                {new Date(task.dueDate).toLocaleDateString()}
              </Typography>
            </Box>
          )}
        </Box>

        {/* Actions */}
        <Box sx={{ display: 'flex', gap: 0.7, flexWrap: 'wrap', alignItems: 'center', pt: 0.5,
          borderTop: '1px solid #f1f5f9' }}>
          {!task.isArchived && nextStatuses.map(s => (
            <Button
              key={s.value}
              size="small"
              endIcon={<ArrowForwardRoundedIcon sx={{ fontSize: '13px !important' }} />}
              onClick={() => onStatusChange(task.id, s.value)}
              sx={{ fontSize: 11, fontWeight: 600, borderRadius: 2, px: 1.2, py: 0.4,
                border: '1px solid #e2e8f0', color: '#475569', background: '#f8fafc',
                '&:hover': { background: '#f1f5f9', borderColor: '#cbd5e1' }, minWidth: 0 }}
            >
              {s.label}
            </Button>
          ))}

          <Box sx={{ ml: 'auto', display: 'flex', gap: 0.5 }}>
            {!task.isArchived && (
              <Tooltip title="Edit task">
                <IconButton size="small" onClick={() => onEdit(task)}
                  sx={{ color: '#5b6ef5', background: '#eef2ff', borderRadius: 2,
                    '&:hover': { background: '#e0e7ff' }, width: 28, height: 28 }}>
                  <EditRoundedIcon sx={{ fontSize: 14 }} />
                </IconButton>
              </Tooltip>
            )}
            {canArchive && (
              <Tooltip title="Archive task">
                <IconButton size="small" onClick={() => onArchive(task.id)}
                  sx={{ color: '#d97706', background: '#fffbeb', borderRadius: 2,
                    '&:hover': { background: '#fef3c7' }, width: 28, height: 28 }}>
                  <Inventory2OutlinedIcon sx={{ fontSize: 14 }} />
                </IconButton>
              </Tooltip>
            )}
            <Tooltip title="Delete task">
              <IconButton size="small" onClick={() => onDelete(task.id)}
                sx={{ color: '#ef4444', background: '#fff1f2', borderRadius: 2,
                  '&:hover': { background: '#fecaca' }, width: 28, height: 28 }}>
                <DeleteOutlineRoundedIcon sx={{ fontSize: 14 }} />
              </IconButton>
            </Tooltip>
          </Box>
        </Box>
      </Box>
    </motion.div>
  );
}
