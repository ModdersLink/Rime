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
	/// StormCurveListenerComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStormCurveListenerComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// StormCurveListeners: 'StormCurveListenerCollection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { OutputAboveEventHashes: null, OutputBelowEventHashes: null, Curves: null, OutputPropertyHashes: null } in Glacier, { OutputBelowEventHashes: null, Curves: null, OutputPropertyHashes: null, OutputAboveEventHashes: null } in Kingston.<br/>
		/// </remarks>
		IStormCurveListenerCollection StormCurveListeners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
