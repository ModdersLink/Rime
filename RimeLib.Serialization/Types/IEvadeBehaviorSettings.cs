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
	/// EvadeBehaviorSettings, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IEvadeBehaviorSettings :
		IDataContainer
	{
		/// <remarks>
		/// MoveSettings: 'MoveSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IMoveSettings? MoveSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinEvadeDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 5.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MinEvadeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxExpansionCount: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 3 in Incom, Walrus.<br/>
		/// </remarks>
		int MaxExpansionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostEvadePauseDuration: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float PostEvadePauseDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvadeBreakoutMinTime: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 2.0 in Incom, Walrus.<br/>
		/// </remarks>
		float EvadeBreakoutMinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvadeSettingsFriendly: 'EvadeDataSettings' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { MinEvadeDistance: 5.0, MaxExpansionCount: 3, PostEvadePauseDuration: 0.0 } in Tunguska.<br/>
		/// </remarks>
		IEvadeDataSettings EvadeSettingsFriendly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvadeSettingsEnemy: 'EvadeDataSettings' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { MinEvadeDistance: 5.0, MaxExpansionCount: 3, PostEvadePauseDuration: 0.0 } in Tunguska.<br/>
		/// </remarks>
		IEvadeDataSettings EvadeSettingsEnemy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
