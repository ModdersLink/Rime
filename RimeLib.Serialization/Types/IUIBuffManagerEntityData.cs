///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UIBuffManagerEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIBuffManagerEntityData :
		IUIWidgetsContainerDataProviderBaseData
	{
		/// <remarks>
		/// ChilledDisplayEntry: 'UIHealthBarStatusEffectDisplayEntry' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Icon: null, StatusType: 0, StackThresholdInputFieldHash: 0, CurrentStacksInputFieldHash: 0, DisplayName: { StringId: 0 }, IsActiveInputFieldHash: 0 } in Morrison.<br/>
		/// </remarks>
		IUIHealthBarStatusEffectDisplayEntry ChilledDisplayEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectDisplayEntries: 'UIHealthBarStatusEffectDisplayEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIHealthBarStatusEffectDisplayEntry> StatusEffectDisplayEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prefixes: 'UIBuffPrefix[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIBuffPrefix?> Prefixes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameEffects: 'UIBuffFromGameEffect[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIBuffFromGameEffect?> GameEffects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChilledStackThreshold: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float ChilledStackThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChilledCurrentStacks: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float ChilledCurrentStacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfBuffsOutput: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 5 in Morrison.<br/>
		/// </remarks>
		int NumberOfBuffsOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitingTimeSec: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.25 in Morrison.<br/>
		/// </remarks>
		float ExitingTimeSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChilledIsActive: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool ChilledIsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
