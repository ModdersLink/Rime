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
	/// UngroupedDoorDamageTriggerEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IUngroupedDoorDamageTriggerEntityData :
		IDoorDamageTriggerEntityData
	{
		/// <remarks>
		/// door: 'DoorComponentData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDoorComponentData? door
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Boxes: 'AxisAlignedBox[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAxisAlignedBox> Boxes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
