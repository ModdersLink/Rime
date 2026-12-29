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
	/// RetargetTransformEntityData, declared in Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IRetargetTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// ServerUpdatePass: 'UpdatePass' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 5 in Havana.<br/>
		/// </remarks>
		UpdatePass ServerUpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentName: 'CString[]' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<string> ComponentName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassClientTranformImmediately: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool PassClientTranformImmediately
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyOwnerTransform: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: false in Havana.<br/>
		/// </remarks>
		bool ApplyOwnerTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
