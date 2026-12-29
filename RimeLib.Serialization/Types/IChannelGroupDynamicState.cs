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
	/// ChannelGroupDynamicState, declared in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IChannelGroupDynamicState
	{
		/// <remarks>
		/// FloatChannelValues: 'Float32[]' in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<float> FloatChannelValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuatChannelValues: 'Quat[]' in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IQuat> QuatChannelValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Madden25, Talladega, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
