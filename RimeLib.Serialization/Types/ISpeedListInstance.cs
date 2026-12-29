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
	/// SpeedListInstance, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface ISpeedListInstance
	{
		/// <remarks>
		/// speedListId: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint speedListId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// localisedNameStringId: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string localisedNameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// speedListTypeId: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint speedListTypeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// eventList: 'UInt32[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<uint> eventList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// awards: 'AwardInstance[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IAwardInstance> awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
