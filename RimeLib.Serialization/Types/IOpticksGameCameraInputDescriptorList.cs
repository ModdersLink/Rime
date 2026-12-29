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
	/// OpticksGameCameraInputDescriptorList, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksGameCameraInputDescriptorList :
		IDataContainer
	{
		/// <remarks>
		/// Array: 'OpticksGameCameraInputDescriptor[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<IOpticksGameCameraInputDescriptor?> Array
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
