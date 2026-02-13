import { useState, useEffect } from "react";
import { Button } from "@/components/ui/button";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Plus, Power } from "lucide-react";
import { useAuth } from "@/context/AuthContext";
import { toast } from "sonner";
import { Spinner } from "@/components/ui/spinner";
import { mockLocationOperators, type LocationOperator } from "@/mockingfiles/locationOperatorMocks";
import { locationOperatorService } from "@/services/API/locationOperatorApi";
import { LocationOperatorDialog } from "@/components/dialogs/LocationOperator/LocationOperatorDialog";
import { mockLocations } from "@/mockingfiles/locationMocks";

export function LocationOperatorsPage() {
  const { user } = useAuth();

  // Dialog state - unified for create/edit/view
  type DialogMode = "create" | "edit" | "view";
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogMode, setDialogMode] = useState<DialogMode>("create");
  const [selectedOperator, setSelectedOperator] = useState<LocationOperator | null>(null);

  // Using mock data for now (API not ready yet)
  const [operators, setOperators] = useState<LocationOperator[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  
  const locations = mockLocations.filter((loc) => loc.companyId === (user?.companyId || "comp-1"));

  useEffect(() => {
    // Simulate loading operators from the API
    setIsLoading(true);
    setTimeout(() => {
      const companyOperators = mockLocationOperators.filter(
        (op) => op.companyId === (user?.companyId || "comp-1")
      );
      setOperators(companyOperators);
      setIsLoading(false);
    }, 300);
  }, [user?.companyId]);

  // Open create dialog
  const handleOpenCreate = () => {
    setSelectedOperator(null);
    setDialogMode("create");
    setDialogOpen(true);
  };

  // Open view details dialog
  const handleViewDetails = (operator: LocationOperator) => {
    setSelectedOperator(operator);
    setDialogMode("view");
    setDialogOpen(true);
  };

  // Open edit dialog
  const handleEdit = (operator: LocationOperator) => {
    setSelectedOperator(operator);
    setDialogMode("edit");
    setDialogOpen(true);
  };

  // Handle dialog success (create/edit)
  const handleDialogSuccess = () => {
    toast.success(
      dialogMode === "create" 
        ? "Operator created successfully!" 
        : "Operator updated successfully!"
    );
  };

  const handleToggleActive = async (operator: LocationOperator) => {
    try {
      await locationOperatorService.updateLocationOperator({
        id: operator.id,
        isActive: !operator.isActive,
      });
      
      // Update local state
      const updatedOperators = operators.map((op) =>
        op.id === operator.id ? { ...op, isActive: !op.isActive } : op
      );
      setOperators(updatedOperators);
      
      toast.success(`Operator ${!operator.isActive ? 'activated' : 'deactivated'}`);
    } catch (error) {
      toast.error("Could not update operator status");
      console.error(error);
    }
  };

  // Prepare defaultValues for dialog
  const getDialogDefaultValues = () => {
    if (!selectedOperator || dialogMode === "create") return undefined;
    
    // Split FullName for edit mode
    const nameParts = selectedOperator.fullName.split(' ');
    const lastName = nameParts.pop() || '';
    const firstName = nameParts.join(' ') || '';
    
    return {
      id: selectedOperator.id,
      firstName,
      lastName,
      email: selectedOperator.email,
      locationId: selectedOperator.locationId || undefined,
    };
  };

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-3xl font-bold mb-2">Location Operators</h1>
          <p className="text-muted-foreground">
            Manage operators who work at your arcade location
          </p>
        </div>
        <Button onClick={handleOpenCreate}>
          <Plus className="mr-2 h-4 w-4" />
          Add Operator
        </Button>
      </div>

      <div className="rounded-lg border bg-card">
        {isLoading ? (
          <div className="p-6 flex items-center justify-center">
            <div className="flex items-center gap-3">
              <Spinner className="h-5 w-5" />
              <p className="text-sm text-muted-foreground">Loading operators...</p>
            </div>
          </div>
        ) : !operators || operators.length === 0 ? (
          <div className="p-6">
            <p className="text-sm text-muted-foreground">
              No operators yet. Add your first operator.
            </p>
          </div>
        ) : (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Name</TableHead>
                <TableHead>Email</TableHead>
                <TableHead>Location</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Actions</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {operators.map((operator) => (
                <TableRow key={operator.id}>
                  <TableCell className="font-medium">{operator.fullName}</TableCell>
                  <TableCell>{operator.email}</TableCell>
                  <TableCell>
                    {operator.locationName || "Not assigned"}
                  </TableCell>
                  <TableCell>
                    <span className={`text-xs px-2 py-0.5 rounded ${operator.isActive ? 'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200' : 'bg-gray-100 text-gray-800 dark:bg-gray-800 dark:text-gray-200'}`}>
                      {operator.isActive ? "Active" : "Inactive"}
                    </span>
                  </TableCell>
                  <TableCell className="text-right">
                    <div className="flex items-center justify-end gap-2">
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => handleToggleActive(operator)}
                        className="p-2"
                        aria-label={operator.isActive ? "Deactivate operator" : "Activate operator"}
                      >
                        <Power 
                          className={`h-5 w-5 transition-colors ${
                            operator.isActive 
                              ? "text-green-600 hover:text-green-700 dark:text-green-500" 
                              : "text-red-600 hover:text-red-700 dark:text-red-500"
                          }`}
                        />
                      </Button>
                      <Button 
                        variant="ghost" 
                        size="sm"
                        onClick={() => handleEdit(operator)}
                      >
                        Edit
                      </Button>
                      <Button 
                        variant="ghost" 
                        size="sm"
                        onClick={() => handleViewDetails(operator)}
                      >
                        View
                      </Button>
                    </div>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        )}
      </div>

      {/* Unified LocationOperator Dialog */}
      <LocationOperatorDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        mode={dialogMode}
        companyId={user?.companyId || "comp-1"}
        locations={locations}
        defaultValues={getDialogDefaultValues()}
        onSuccess={handleDialogSuccess}
      />
    </div>
  );
}
