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
	/// FC_CustomGesture, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_CustomGesture :
		IDataContainer
	{
		/// <remarks>
		/// Gesture: 'FC_GestureGameStateMapping' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFC_GestureGameStateMapping? Gesture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameOverride: 'CString' in Beyond, Morrison.<br/>
		/// Flags: LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "" in Beyond, Morrison.<br/>
		/// </remarks>
		string NameOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
