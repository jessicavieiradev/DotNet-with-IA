interface TabButtonProps {
  label: string;
  isActive: boolean;
  onClick: () => void;
}

const TabButton = ({ label, isActive, onClick }: TabButtonProps) => {
  return (
    <button
      onClick={onClick}
      className={`
        px-6 py-2 m-2 rounded-lg transition-all duration-300 ease-in-out
        border font-medium text-sm
        ${isActive 
          ? "bg-white/20 border-white/40 shadow-[0_0_15px_rgba(255,255,255,0.3)] text-white" 
          : "bg-white/5 border-white/10 text-gray-300 hover:bg-white/10 hover:border-white/30 hover:shadow-[0_0_10px_rgba(255,255,255,0.2)]"
        }
        backdrop-blur-md
      `}
    >
      {label}
    </button>
  );
};

export default TabButton;