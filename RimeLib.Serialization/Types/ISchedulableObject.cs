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
	/// SchedulableObject, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableObject :
		IAbstractConnectorSchedulableObject
	{
		/// <remarks>
		/// Format: 'BlueMoonEditorFormat' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: 4 in Incom, PVZGW3.<br/>
		/// </remarks>
		BlueMoonEditorFormat Format
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Properties: 'AbstractChildSchedulableData[]' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IList<IAbstractChildSchedulableData?> Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
