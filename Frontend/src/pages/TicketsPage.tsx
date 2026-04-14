import { useEffect, useState, useCallback } from "react";
import { TicketStatus } from "../types/ticket";
import { useAppDispatch, useAppSelector } from "../redux/store";
import { fetchTickets, addTicketWithImage } from "../redux/ticketSlice";
import { useDebounce } from "../hooks/useDebounce";
import SearchBar from "../components/SearchBar";
import StatusFilter from "../components/StatusFilter";
import TicketTable from "../components/TicketTable";
import CreateTicketModal from "../components/CreateTicketModal";
import toast from "react-hot-toast";
import { Box, Typography, Button, Container } from "@mui/material";
import AddIcon from "@mui/icons-material/Add";

export default function TicketsPage() {
  const dispatch = useAppDispatch();
  const { tickets, loading } = useAppSelector((state) => state.tickets);
  const [statusFilter, setStatusFilter] = useState<TicketStatus | "">("");
  const [searchTerm, setSearchTerm] = useState("");
  const [modalOpen, setModalOpen] = useState(false);

  const debouncedSearch = useDebounce(searchTerm, 400);

  const loadTickets = useCallback(() => {
    dispatch(
      fetchTickets({
        status: statusFilter || undefined,
        search: debouncedSearch || undefined,
      })
    );
  }, [dispatch, statusFilter, debouncedSearch]);

  useEffect(() => {
    loadTickets();
  }, [loadTickets]);

  const handleCreate = async (formData: FormData) => {
    try {
      await dispatch(addTicketWithImage(formData)).unwrap();
      toast.success("Ticket created successfully!");
      setModalOpen(false);
      loadTickets();
    } catch {
      toast.error("Failed to create ticket.");
    }
  };

  return (
    <Container maxWidth="lg" sx={{ py: 3 }}>
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 3 }}>
        <Typography variant="h4" fontWeight={700}>
          Support Tickets
        </Typography>
        <Button
          variant="contained"
          startIcon={<AddIcon />}
          onClick={() => setModalOpen(true)}
        >
          New Ticket
        </Button>
      </Box>
      <Box sx={{ display: "flex", gap: 2, mb: 3 }}>
        <SearchBar value={searchTerm} onChange={setSearchTerm} />
        <StatusFilter value={statusFilter} onChange={setStatusFilter} />
      </Box>
      <TicketTable tickets={tickets} loading={loading} />
      <CreateTicketModal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        onSubmit={handleCreate}
      />
    </Container>
  );
}
