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
	/// ConsumableTriggerEntityData, declared in Casablanca, Havana, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IConsumableTriggerEntityData :
		ITriggerEntityData
	{
		/// <remarks>
		/// ConsumableUnlock: 'ConsumableUnlock' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IConsumableUnlock? ConsumableUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCode: 'CString' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		string StatCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Persistent: 'Boolean' in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool Persistent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncrementalConsumable: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool IncrementalConsumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendTelemetry: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool SendTelemetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableGroup: 'ConsumableGroup' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		ConsumableGroup ConsumableGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
