-- Puts the level in the game's list, and mounts what it needs when it loads.
local MOD = @MOD@
local NAME = @LEVEL@
local TITLE = @TITLE@
local MODES = @MODES@
local MOUNT = @SUPERBUNDLES@

local LIKE = 'levels/mp_012/mp_012'
local LEVELS = Guid('4b6d07d6-f84d-11dd-be32-c64eaca26b06')

local function Log(p_Text)
	print('[' .. MOD .. '] ' .. (SharedUtils:IsClientModule() and 'client ' or 'server ') .. p_Text)
end

-- Adds a copy of a stock level's description. The list can only grow once everything in it is loaded.
local function List(p_Report)
	p_Report = _G[p_Report.typeInfo.name](p_Report)
	local s_Like = nil
	for _, l_Level in ipairs(p_Report.builtLevels) do
		if l_Level.isLazyLoaded then
			return false
		end
		local s_Level = LevelDescriptionAsset(l_Level)
		if s_Level.levelName == NAME then
			return true
		end
		if s_Level.levelName:lower() == LIKE then
			s_Like = s_Level
		end
	end
	if s_Like == nil then
		Log('the stock level to copy the description of is missing')
		return true
	end
	local s_Own = LevelDescriptionAsset(s_Like:Clone(Guid(@ID@)))
	s_Own.name = NAME .. '/Description_Win32'
	s_Own.levelName = NAME
	s_Own.categories[1].mode:clear()
	for _, l_Mode in ipairs(MODES) do
		s_Own.categories[1].mode:add(l_Mode)
	end
	pcall(function() s_Own.description.name = TITLE end)@LOADING@
	p_Report:MakeWritable()
	p_Report.builtLevels:add(s_Own)
	Log('listed as level ' .. #p_Report.builtLevels)
	return true
end

local function Watch(p_Report)
	if List(p_Report) then
		return
	end
	local s_Left = 0
	for _, l_Level in ipairs(_G[p_Report.typeInfo.name](p_Report).builtLevels) do
		if l_Level.isLazyLoaded then
			s_Left = s_Left + 1
			l_Level:RegisterLoadHandlerOnce(function()
				s_Left = s_Left - 1
				if s_Left == 0 then
					List(p_Report)
				end
			end)
		end
	end
end

local s_Partition = ResourceManager:FindDatabasePartition(LEVELS)
if s_Partition ~= nil then
	Watch(s_Partition.primaryInstance)
else
	ResourceManager:RegisterPartitionLoadHandlerOnce(LEVELS, function(p_Partition)
		Watch(p_Partition.primaryInstance)
	end)
end

Events:Subscribe('Level:LoadResources', function(p_Level)
	-- Other levels do not need it.
	if tostring(p_Level):lower() ~= NAME:lower() then
		return
	end
	Log('mounts for ' .. p_Level)
	for _, l_Name in ipairs(MOUNT) do
		ResourceManager:MountSuperBundle(l_Name)
	end
end)

Events:Subscribe('Level:Loaded', function(p_Level, p_Mode)
	if tostring(p_Level):lower() == NAME:lower() then
		Log('LOADED ' .. p_Level .. ' ' .. tostring(p_Mode))
	end
end)
