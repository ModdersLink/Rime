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
	/// DataObserverComponent, declared in FC25, FC26, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier.<br/>
	/// </remarks>
	public interface IDataObserverComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Observers: 'DataObserverDescription[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IDataObserverDescription> Observers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObserversRuntime: 'DataObserverDescriptionRuntime[]' in FC25, FC26, Glacier.<br/>
		/// Flags: none in FC25, FC26, Glacier.<br/>
		/// </remarks>
		IList<IDataObserverDescriptionRuntime> ObserversRuntime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
