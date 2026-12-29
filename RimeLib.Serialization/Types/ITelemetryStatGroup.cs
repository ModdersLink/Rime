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
	/// TelemetryStatGroup, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITelemetryStatGroup
	{
		/// <remarks>
		/// Stats: 'StatReference[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IStatReference?> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'TelemetryStatTriggerType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TelemetryStatTriggerType Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupType: 'TelemetryStatGroupType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TelemetryStatGroupType GroupType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnInit: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool TriggerOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
