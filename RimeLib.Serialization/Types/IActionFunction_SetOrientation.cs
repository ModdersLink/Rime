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
	/// ActionFunction_SetOrientation, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IActionFunction_SetOrientation :
		IActionFunction
	{
		/// <remarks>
		/// Position: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationMode: 'OrientationMode' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		OrientationMode OrientationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnTerminate: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ResetOnTerminate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
