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
	/// AISuspicionData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IAISuspicionData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// States: 'SuspicionState[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ISuspicionState> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuspicionPauseBeforeDecrementing: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float SuspicionPauseBeforeDecrementing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToFullyDepleteSuspicion: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 10.0 in Casablanca.<br/>
		/// </remarks>
		float TimeToFullyDepleteSuspicion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
